using Microsoft.EntityFrameworkCore;
using ParkSmart.API.Data;
using ParkSmart.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is missing. Configure it with .NET user-secrets or the ConnectionStrings__DefaultConnection environment variable.");

builder.Services.AddDbContext<ParkSmartDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ParkingService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();