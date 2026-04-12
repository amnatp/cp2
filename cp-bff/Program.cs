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

app.Run();
