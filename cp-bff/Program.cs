using System.Security.Claims;
using cp_data.Data;
using cp_data.Models;
using cp_data.Repositories;
using cp_data.ViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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
app.MapGet("/api/shipments", async (int? page, int? pageSize, ClaimsPrincipal user,
    IamContext iam, IShipmentRepository repo, CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null || string.IsNullOrWhiteSpace(cu.CustomerCode))
        return Results.Forbid();

    var shipments = await repo.GetShipmentsAsync(cu.CustomerCode, page ?? 1, pageSize ?? 200, ct);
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
app.MapGet("/api/dashboard", async (ClaimsPrincipal user, IamContext iam,
    IShipmentRepository repo, CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null || string.IsNullOrWhiteSpace(cu.CustomerCode))
        return Results.Forbid();

    var all = (await repo.GetShipmentsAsync(cu.CustomerCode, page: 1, pageSize: 500, ct)).ToList();

    var byStatus = all
        .GroupBy(s => s.Status)
        .ToDictionary(g => g.Key, g => g.Count());

    var inTransit = byStatus.GetValueOrDefault("In Transit", 0);
    var delayed   = byStatus.GetValueOrDefault("Delayed", 0);

    var exceptions = all
        .Where(s => s.Status == "Delayed")
        .Take(5)
        .Select(s => new { id = s.Id, title = "Shipment delayed", severity = "High" })
        .ToList<object>();

    var recent = all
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

    var donutData = byStatus
        .Select(kv => new { name = kv.Key, value = kv.Value })
        .OrderByDescending(d => d.value)
        .ToList<object>();

    return Results.Ok(new
    {
        kpis = new { otif = (int?)null, delayed, clearanceDays = (double?)null, inTransit },
        donutData,
        exceptions,
        recent,
    });
})
.RequireAuthorization()
.WithName("GetDashboard");

// ── GET /api/value-spending ───────────────────────────────────────────────────
app.MapGet("/api/value-spending", async (int? year, int? page, int? pageSize,
    ClaimsPrincipal user, IamContext iam, IValueSpendingRepository repo, CancellationToken ct) =>
{
    var cu = await ResolveCustomer(user, iam, ct);
    if (cu is null || string.IsNullOrWhiteSpace(cu.CustomerCode))
        return Results.Forbid();

    var y      = year ?? DateTime.UtcNow.Year;
    var result = await repo.GetValueSpendingAsync(cu.CustomerCode, y, page ?? 1, pageSize ?? 200, ct);
    return Results.Ok(result);
})
.RequireAuthorization()
.WithName("GetValueSpending");

app.Run();
