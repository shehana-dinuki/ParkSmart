namespace ParkSmart.API.DTOs;

public record ParkingLocationDto(
    int Id,
    string Name,
    string Address,
    double Latitude,
    double Longitude,
    int TotalSpaces,
    decimal HourlyRate
);