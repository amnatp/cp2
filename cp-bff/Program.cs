using System.Security.Claims;
using System.Globalization;
using cp_bff.Services;
using cp_data.Data;
using cp_data.Models;
using cp_data.Repositories;
using cp_data.ViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

// Force invariant (Gregorian) culture so DateTime.ToString("yyyy-MM-dd") never
// renders Thai Buddhist Era years on hosts where the OS locale is th-TH.
CultureInfo.DefaultThreadCurrentCulture   = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// ── CORS ─────────────────────────────────────────────────────────────────────
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:5173")
     .AllowAnyHeader()
     .AllowAnyMethod()));

// ── Entra ID JWT Bearer auth ──────────────────────────────────────────────────
var azureAd = builder.Configuration.GetSection("AzureAd");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.Authority = $"{azureAd["Instance"]}{azureAd["TenantId"]}/v2.0";
        // Accept both the Application ID URI format and the bare GUID form
        // that Entra v2 may issue depending on the registration setup.
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer   = true,
            ValidateAudience = true,
            // v1 tokens: iss = https://sts.windows.net/{tenant}/
            // v2 tokens: iss = https://login.microsoftonline.com/{tenant}/v2.0
            // Accept both until accessTokenAcceptedVersion=2 is set in the API manifest.
            ValidIssuers = new[]
            {
                $"https://sts.windows.net/{azureAd["TenantId"]}/",
                $"https://login.microsoftonline.com/{azureAd["TenantId"]}/v2.0",
            },
            ValidAudiences   = new[]
            {
                azureAd["Audience"],   // api://8ce4b23f-...
                azureAd["ClientId"],   // bare GUID
            },
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            NameClaimType            = "preferred_username",
        };
        opt.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                Console.Error.WriteLine(
                    $"[JWT] FAILED: {ctx.Exception.GetType().Name}: {ctx.Exception.Message}");
                return Task.CompletedTask;
            },
            OnChallenge = ctx =>
            {
                if (ctx.AuthenticateFailure is not null)
                    Console.Error.WriteLine(
                        $"[JWT] CHALLENGE error={ctx.Error} desc={ctx.ErrorDescription}");
                return Task.CompletedTask;
            },
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

// ── Databases ─────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<OneDatabaseContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("OneDatabase")));

builder.Services.AddDbContext<IamContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("IamDatabase")));

// ── 17track HTTP client ───────────────────────────────────────────────────────
var trackInfo = builder.Configuration.GetSection("TrackInfo");
builder.Services
    .AddHttpClient(
        "TrackInfoClient",
        client =>
        {
            var baseUrl = trackInfo["BaseUrl"]
                ?? throw new InvalidOperationException("TrackInfo:BaseUrl is not configured.");
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add("17token", trackInfo["ApiToken"] ?? string.Empty);
        });

builder.Services.AddTransient<IAwbTrackingService, AwbTrackingService>();

// ── Sinay container-tracking HTTP client ──────────────────────────────────────
var sinaySection = builder.Configuration.GetSection("Sinay");
builder.Services.AddHttpClient("SinayApi", client =>
{
    var baseUrl = sinaySection["BaseUrl"] ?? "https://api.sinay.ai/container-tracking/api/v2/";
    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Add("accept", "application/json");
    var apiKey = sinaySection["ApiKey"];
    if (!string.IsNullOrWhiteSpace(apiKey))
    {
        client.DefaultRequestHeaders.Add("API_KEY", apiKey);
        client.DefaultRequestHeaders.Add("x-api-key", apiKey);
    }
});
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ISinayService, SinayService>();

// ── ETL cross-border tracking HTTP client ─────────────────────────────────────
var etlSection = builder.Configuration.GetSection("Etl");
builder.Services.AddHttpClient("EtlApi", client =>
{
    var baseUrl = etlSection["BaseUrl"] ?? "http://API.MyEuroAsia.Com/API/";
    client.BaseAddress = new Uri(baseUrl);
    var apiKey = etlSection["ApiKey"] ?? string.Empty;
    if (!string.IsNullOrWhiteSpace(apiKey))
        client.DefaultRequestHeaders.Add("X-ETL-Key", apiKey);
});
builder.Services.AddSingleton<IEtlTrackingService, EtlTrackingService>();

// ── Repositories ─────────────────────────────────────────────────────────────
builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();
builder.Services.AddScoped<IKpiRepository, KpiRepository>();
builder.Services.AddScoped<IValueSpendingRepository, ValueSpendingRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// ── Helper: resolve CustomerUser from Entra token ────────────────────────────
// preferred_username == email stored as CustomerUser.Id in the iam DB
static async Task<CustomerUser?> ResolveCustomer(ClaimsPrincipal user, IamContext iam, CancellationToken ct)
{
    var email = user.FindFirstValue("preferred_username")
             ?? user.FindFirstValue(ClaimTypes.Upn)
             ?? user.FindFirstValue(ClaimTypes.Email);

    if (string.IsNullOrWhiteSpace(email)) return null;
    return await iam.CustomerUsers.FindAsync([email], ct);
}

static DateTime? GetPeriodCutoff(string? period)
{
    var today = DateTime.UtcNow.Date;
    return period?.ToLowerInvariant() switch
    {
        "ytd" => new DateTime(today.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        "mtd" => new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc),
        "wtd" => today.AddDays(-(((int)today.DayOfWeek + 6) % 7)),
        _ => null,
    };
}

static bool IsInDashboardPeriod(ShipmentDto shipment, DateTime? cutoff)
{
    if (!cutoff.HasValue) return true;

    var primary = shipment.ImportOrExport == "Export" ? shipment.Etd : shipment.Eta;
    var secondary = shipment.ImportOrExport == "Export" ? shipment.Eta : shipment.Etd;

    if (DateTime.TryParse(primary, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var primaryDate))
        return primaryDate >= cutoff.Value;
    if (DateTime.TryParse(secondary, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var secondaryDate))
        return secondaryDate >= cutoff.Value;
    return false;
}

static List<ShipmentDto> ApplyDashboardShipmentCriteria(
    IEnumerable<ShipmentDto> source,
    string? period,
    string? direction,
    string? service = null)
{
    var cutoff = GetPeriodCutoff(period);
    var filtered = source.Where(s => IsInDashboardPeriod(s, cutoff));

    if (!string.IsNullOrWhiteSpace(direction) && !direction.Equals("all", StringComparison.OrdinalIgnoreCase))
    {
        var dir = direction.Equals("import", StringComparison.OrdinalIgnoreCase) ? "Import" : "Export";
        filtered = filtered.Where(s => s.ImportOrExport == dir);
    }

    if (!string.IsNullOrWhiteSpace(service) && !service.Equals("all", StringComparison.OrdinalIgnoreCase))
        filtered = filtered.Where(s => s.Service == service);

    return filtered.ToList();
}

static int? QueryInt(HttpRequest request, string key) =>
    int.TryParse(request.Query[key].ToString(), out var value) ? value : null;

static string? QueryString(HttpRequest request, string key)
{
    var value = request.Query[key].ToString();
    return string.IsNullOrWhiteSpace(value) ? null : value;
}

// ── GET /api/me ───────────────────────────────────────────────────────────────
app.MapGet("/api/me", async (ClaimsPrincipal user, IamContext iam, CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null) return Results.Forbid();
    return Results.Ok(new { cu.Id, cu.CustomerCode, cu.CompanyName });
})
.RequireAuthorization()
.WithName("GetMe");

// ── GET /api/shipments ────────────────────────────────────────────────────────
app.MapGet("/api/shipments", async (ClaimsPrincipal user, HttpRequest request,
    IamContext iam, IShipmentRepository repo, CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null || string.IsNullOrWhiteSpace(cu.CustomerCode))
        return Results.Forbid();

    var page = QueryInt(request, "page");
    var pageSize = QueryInt(request, "pageSize");
    var period = QueryString(request, "period");
    var direction = QueryString(request, "direction");
    var service = QueryString(request, "service");

    var hasDashboardCriteria = !string.IsNullOrWhiteSpace(period)
        || !string.IsNullOrWhiteSpace(direction)
        || !string.IsNullOrWhiteSpace(service);

    var shipments = (await repo.GetShipmentsAsync(
        cu.CustomerCode,
        hasDashboardCriteria ? 1 : page ?? 1,
        hasDashboardCriteria ? pageSize ?? 5000 : pageSize ?? 200,
        ct)).ToList();

    if (hasDashboardCriteria)
        shipments = ApplyDashboardShipmentCriteria(shipments, period, direction, service);

    return Results.Ok(shipments);
})
.RequireAuthorization()
.WithName("GetShipments");

// ── GET /api/kpi ──────────────────────────────────────────────────────────────
app.MapGet("/api/kpi", async (int? page, int? pageSize, ClaimsPrincipal user,
    IamContext iam, IKpiRepository repo, CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null || string.IsNullOrWhiteSpace(cu.CustomerCode))
        return Results.Forbid();

    var entries = await repo.GetKpiEntriesAsync(cu.CustomerCode, page ?? 1, pageSize ?? 200, ct);
    return Results.Ok(entries);
})
.RequireAuthorization()
.WithName("GetKpi");

// ── POST /api/kpi ─────────────────────────────────────────────────────────────
app.MapPost("/api/kpi", async (KpiEntryCreateDto dto, ClaimsPrincipal user,
    IamContext iam, OneDatabaseContext db, IKpiRepository repo, CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null || string.IsNullOrWhiteSpace(cu.CustomerCode))
        return Results.Forbid();

    if (string.IsNullOrWhiteSpace(dto.Service))
        return Results.BadRequest("Service is required.");
    if (dto.Month < 1 || dto.Month > 12)
        return Results.BadRequest("Month must be 1–12.");
    if (dto.Year < 2000 || dto.Year > 2100)
        return Results.BadRequest("Year is out of range.");

    // Resolve short customer code to customer.Id in OneDatabase
    var codes = cu.CustomerCode
        .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    var allCustomers = await db.Customers
        .Where(c => c.SysfreightCustomerCodes != null)
        .Select(c => new { c.Id, c.SysfreightCustomerCodes })
        .ToListAsync(ct);

    var customerId = allCustomers
        .Where(c => codes.Any(code =>
            c.SysfreightCustomerCodes!
                .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Contains(code, StringComparer.OrdinalIgnoreCase)))
        .Select(c => c.Id)
        .FirstOrDefault();

    if (customerId is null)
        return Results.Forbid();

    var submittedBy = user.FindFirstValue("preferred_username")
                   ?? user.FindFirstValue(ClaimTypes.Upn)
                   ?? user.FindFirstValue(ClaimTypes.Email)
                   ?? "unknown";

    var entryId = await repo.UpsertKpiEntryAsync(customerId, submittedBy, dto, ct);
    return Results.Ok(new { id = entryId });
})
.RequireAuthorization()
.WithName("UpsertKpi");

// ── GET /api/dashboard ───────────────────────────────────────────────────────
app.MapGet("/api/dashboard", async (string? period, string? direction, ClaimsPrincipal user, IamContext iam,
    IShipmentRepository repo, CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null || string.IsNullOrWhiteSpace(cu.CustomerCode))
        return Results.Forbid();

    var all = (await repo.GetShipmentsAsync(cu.CustomerCode, page: 1, pageSize: 5000, ct)).ToList();

    var filtered = ApplyDashboardShipmentCriteria(all, period, direction);

    var byService = filtered
        .GroupBy(s => s.Service)
        .ToDictionary(g => g.Key, g => g.Count());

    static IReadOnlyList<object> TopRoutes(List<ShipmentDto> src, string service, int top = 8) =>
        src.Where(s => s.Service == service)
           .GroupBy(s => $"{(string.IsNullOrWhiteSpace(s.Origin) ? "?" : s.Origin)} → {(string.IsNullOrWhiteSpace(s.Destination) ? "?" : s.Destination)}")
           .Select(g => new { name = g.Key, value = g.Count() })
           .OrderByDescending(x => x.value)
           .Take(top)
           .ToList<object>();

    static IReadOnlyList<object> TopRoutesByContainers(List<ShipmentDto> src, string service, int top = 8) =>
        src.Where(s => s.Service == service && new[] { "SE", "PSE", "JSE", "KSE", "FC", "SI", "PSI", "JSI", "KSI" }.Contains(s.JobType))
           .GroupBy(s => $"{(string.IsNullOrWhiteSpace(s.Origin) ? "?" : s.Origin)} → {(string.IsNullOrWhiteSpace(s.Destination) ? "?" : s.Destination)}")
           .Select(g => new { name = g.Key, value = g.Sum(s => s.TotalContainers ?? 0) })
           .Where(x => x.value > 0)
           .OrderByDescending(x => x.value)
           .Take(top)
           .ToList<object>();

    var airRoutes         = TopRoutes(filtered, "AIR");
    var seaRoutes         = TopRoutesByContainers(filtered, "SEA");
    var crossBorderRoutes = TopRoutes(filtered, "CROSS_BORDER");

    var today2 = DateOnly.FromDateTime(DateTime.Today);
    var bookedThreshold  = today2.AddDays(3);
    var transitEtdCutoff = today2.AddDays(3);
    var transitEtaCutoff = today2.AddDays(-1);
    var inTransit = all.Count(s =>
        s.Etd != null && s.Eta != null &&
        DateOnly.TryParse(s.Etd, out var tEtd) &&
        DateOnly.TryParse(s.Eta, out var tEta) &&
        tEtd < transitEtdCutoff &&
        tEta > transitEtaCutoff);
    var arrivingCutoff = today2.AddDays(3);
    var arriving = all.Count(s =>
        s.Eta != null &&
        DateOnly.TryParse(s.Eta, out var aEta) &&
        aEta >= today2 && aEta <= arrivingCutoff);

    var exceptions = filtered
        .Where(s => s.Status == "Delayed")
        .Take(5)
        .Select(s => new { id = s.Id, title = "Shipment delayed", severity = "High" })
        .ToList<object>();

    var recent = filtered
        .OrderByDescending(s => s.CreatedDateTime)
        .Take(5)
        .Select(s => new
        {
            id     = s.Id,
            route  = $"{s.Origin} → {s.Destination}",
            status = s.Status,
            eta    = s.Eta,
        })
        .ToList<object>();

    var total = filtered.Count;

    var booked = all.Count(s =>
        s.Etd != null &&
        DateOnly.TryParse(s.Etd, out var etd) &&
        etd >= bookedThreshold);

    var delivered = total - booked - inTransit - arriving;

    var donutData = new[]
    {
        new { name = "Booked",     value = booked },
        new { name = "In Transit", value = inTransit },
        new { name = "Arriving",   value = arriving },
        new { name = "Delivered",  value = Math.Max(0, delivered) },
    }.Where(d => d.value > 0).ToList<object>();

    return Results.Ok(new
    {
        kpis = new
        {
            booked, arriving, clearanceDays = (double?)null, inTransit, total,
            delivered = Math.Max(0, delivered),
            air         = byService.GetValueOrDefault("AIR",          0),
            sea         = byService.GetValueOrDefault("SEA",          0),
            customs     = byService.GetValueOrDefault("CUSTOMS",      0),
            inland      = byService.GetValueOrDefault("INLAND",       0),
            crossBorder = byService.GetValueOrDefault("CROSS_BORDER", 0),
        },
        donutData,
        exceptions,
        recent,
        airRoutes,
        seaRoutes,
        crossBorderRoutes,
    });
})
.RequireAuthorization()
.WithName("GetDashboard");

// ── GET /api/value-spending ───────────────────────────────────────────────────
app.MapGet("/api/value-spending", async (int? year,
    ClaimsPrincipal user, IamContext iam, IValueSpendingRepository repo, CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null || string.IsNullOrWhiteSpace(cu.CustomerCode))
        return Results.Forbid();

    var y      = year ?? DateTime.UtcNow.Year;
    var result = await repo.GetValueSpendingAsync(cu.CustomerCode, y, ct);
    return Results.Ok(result);
})
.RequireAuthorization()
.WithName("GetValueSpending");

// ── POST /api/shipments/track ─────────────────────────────────────────────────
app.MapPost("/api/shipments/track", async (
    List<string>? awbs,
    ClaimsPrincipal user,
    IamContext iam,
    IAwbTrackingService trackingService,
    CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null) return Results.Forbid();

    if (awbs is null || awbs.Count == 0)
        return Results.BadRequest("AWB list cannot be empty.");

    if (awbs.Count > 50)
        return Results.BadRequest("Maximum 50 AWBs per request.");

    var (results, rejected) = await trackingService.GetTrackingInfoAsync(awbs, ct);
    return Results.Ok(new { results, rejected });
})
.RequireAuthorization()
.WithName("TrackAirShipments");

// ── GET /api/shipments/sea-track ──────────────────────────────────────────────
// Returns realtime container/booking status from Sinay for a SEA shipment.
// Query params: shipmentNumber, sealine, shipmentType (BK | BL | CN)
app.MapGet("/api/shipments/sea-track", async (
    string? shipmentNumber,
    string? sealine,
    string? shipmentType,
    ClaimsPrincipal user,
    IamContext iam,
    ISinayService sinay,
    CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null) return Results.Forbid();

    if (string.IsNullOrWhiteSpace(shipmentNumber))
        return Results.BadRequest("shipmentNumber is required.");

    var type = string.IsNullOrWhiteSpace(shipmentType) ? "BL" : shipmentType.Trim().ToUpperInvariant();
    var line  = sealine?.Trim() ?? string.Empty;

    try
    {
        var raw = await sinay.GetStatusAsync(shipmentNumber.Trim(), line, type, ct);

        // Map raw Sinay response → stable frontend DTO
        var route = raw.Route;
        var polActual     = route?.Pol?.Actual     ?? false;
        var podActual     = route?.Pod?.Actual     ?? false;
        var postpodActual = route?.Postpod?.Actual ?? false;

        // First voyage found across all container events
        var firstVoyage = raw.Containers?
            .SelectMany(c => c.Events ?? [])
            .FirstOrDefault(e => !string.IsNullOrWhiteSpace(e.Voyage))?.Voyage;

        var dto = new SeaTrackDto
        {
            Status        = raw.Metadata?.ShippingStatus,
            Atd           = polActual     ? route!.Pol!.Date     : null,
            Ata           = podActual     ? route!.Pod!.Date     : null,
            Eta           = !podActual    ? (route?.Pod?.PredictiveEta ?? route?.Pod?.Date) : null,
            GateOutDate   = podActual     ? route!.Pod!.Date     : null,   // pod actual = container can exit
            DeliveredDate = postpodActual ? route!.Postpod!.Date : null,
            Vessel = raw.Vessels?.FirstOrDefault() is { } v
                ? new SeaTrackVesselDto { Name = v.Name, Voyage = firstVoyage }
                : null,
            Containers = (raw.Containers ?? []).Select(c => new SeaTrackContainerDto
            {
                ContainerNumber = c.Number,
                Status          = c.Status,
                Events          = (c.Events ?? []).Select(e => new SeaTrackEventDto
                {
                    EventType   = e.EventCode ?? e.EventType,
                    Description = e.Description,
                    Location    = e.Location?.Name,
                    Date        = e.Date,
                    Vessel      = e.Vessel?.Name,
                    Voyage      = e.Voyage,
                }).ToList(),
            }).ToList(),
        };

        return Results.Ok(dto);
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: (int?)ex.StatusCode ?? 502,
            title: "Sinay API error");
    }
})
.RequireAuthorization()
.WithName("TrackSeaShipment");

// ── GET /api/shipments/cross-track ────────────────────────────────────────────
// Returns cross-border tracking from the ETL (EuroAsia) API.
// Query params: bookingCode (= awbBlNo from the shipment record)
app.MapGet("/api/shipments/cross-track", async (
    string? bookingCode,
    ClaimsPrincipal user,
    IamContext iam,
    IEtlTrackingService etl,
    CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null) return Results.Forbid();

    if (string.IsNullOrWhiteSpace(bookingCode))
        return Results.BadRequest("bookingCode is required.");

    // Extract the last dash-delimited segment (e.g. "CBS-FTL-MY2603L6WZMX" → "MY2603L6WZMX")
    var rawCode = bookingCode.Trim();
    var trackingCode = rawCode.Contains('-')
        ? rawCode[(rawCode.LastIndexOf('-') + 1)..]
        : rawCode;

    try
    {
        var dto = await etl.GetBookingDetailsAsync(trackingCode, ct);
        if (dto is null)
            return Results.NotFound("Booking not found or ETL returned an error.");
        return Results.Ok(dto);
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: (int?)ex.StatusCode ?? 502,
            title: "ETL API error");
    }
})
.RequireAuthorization()
.WithName("TrackCrossBorderShipment");

app.Run();
