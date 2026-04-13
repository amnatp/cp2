using cp_data.Data;
using cp_data.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddDbContext<OneDatabaseContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("OneDatabase")));

builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();
builder.Services.AddScoped<IKpiRepository, KpiRepository>();
builder.Services.AddScoped<IValueSpendingRepository, ValueSpendingRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();
app.UseHttpsRedirection();

app.MapGet("/api/shipments", async (string customerCode, IShipmentRepository repo, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(customerCode))
        return Results.BadRequest("customerCode is required.");

    var shipments = await repo.GetShipmentsAsync(customerCode, ct);
    return Results.Ok(shipments);
})
.WithName("GetShipments");

app.MapGet("/api/kpi", async (string customerId, IKpiRepository repo, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(customerId))
        return Results.BadRequest("customerId is required.");

    var entries = await repo.GetKpiEntriesAsync(customerId, ct);
    return Results.Ok(entries);
})
.WithName("GetKpi");

app.MapGet("/api/value-spending", async (string customerCode, int? year, IValueSpendingRepository repo, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(customerCode))
        return Results.BadRequest("customerCode is required.");

    var y = year ?? DateTime.Now.Year;
    var rows = await repo.GetValueSpendingAsync(customerCode, y, ct);
    return Results.Ok(rows);
})
.WithName("GetValueSpending");

app.Run();
