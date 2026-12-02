var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

var parkingLocations = new List<ParkingLocation>
{
    new(1, "Fort Central Parking", "Colombo Fort", 6.9344, 79.8428, 120, 150m),
    new(2, "Liberty Plaza Parking", "Kollupitiya", 6.9111, 79.8514, 80, 200m),
    new(3, "Moratuwa Town Parking", "Moratuwa", 6.7951, 79.9009, 50, 100m)
};

app.MapGet("/api/parking-locations", () => parkingLocations)
   .WithName("GetParkingLocations");

app.Run();

record ParkingLocation(
    int Id,
    string Name,
    string Address,
    double Latitude,
    double Longitude,
    int TotalSpaces,
    decimal HourlyRate);