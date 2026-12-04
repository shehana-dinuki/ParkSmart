namespace ParkSmart.API.Models;

public record ParkingLocation(
    int Id,
    string Name,
    string Address,
    double Latitude,
    double Longitude,
    int TotalSpaces,
    decimal HourlyRate
);