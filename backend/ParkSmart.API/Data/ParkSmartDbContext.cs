using Microsoft.EntityFrameworkCore;
using ParkSmart.API.Models;

namespace ParkSmart.API.Data;

public class ParkSmartDbContext : DbContext
{
    public ParkSmartDbContext(
        DbContextOptions<ParkSmartDbContext> options)
        : base(options)
    {
    }

    public DbSet<ParkingLocation> ParkingLocations { get; set; }
}