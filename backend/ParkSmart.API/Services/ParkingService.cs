using Microsoft.EntityFrameworkCore;
using ParkSmart.API.Data;
using ParkSmart.API.DTOs;

namespace ParkSmart.API.Services;

public class ParkingService
{
    private readonly ParkSmartDbContext _dbContext;

    public ParkingService(ParkSmartDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<ParkingLocationDto>> GetAllAsync(CancellationToken cancellationToken) =>
        _dbContext.ParkingLocations
            .AsNoTracking()
            .Select(p => new ParkingLocationDto(
                p.Id,
                p.Name,
                p.Address,
                p.Latitude,
                p.Longitude,
                p.TotalSpaces,
                p.HourlyRate))
            .ToListAsync(cancellationToken);


public Task<List<ParkingLocationDto>> SearchAsync(
    string searchTerm,
    CancellationToken cancellationToken)
{
    return _dbContext.ParkingLocations
        .AsNoTracking()
        .Where(p =>
            EF.Functions.ILike(p.Name, $"%{searchTerm}%") ||
            EF.Functions.ILike(p.Address, $"%{searchTerm}%"))
        .Select(p => new ParkingLocationDto(
            p.Id,
            p.Name,
            p.Address,
            p.Latitude,
            p.Longitude,
            p.TotalSpaces,
            p.HourlyRate))
        .ToListAsync(cancellationToken);
}

}