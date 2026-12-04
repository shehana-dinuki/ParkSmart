using Microsoft.AspNetCore.Mvc;
using ParkSmart.API.Models;

namespace ParkSmart.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParkingLocationsController : ControllerBase
{
    private static readonly List<ParkingLocation> parkingLocations = new()
    {
        new(1, "Fort Central Parking", "Colombo Fort", 6.9344, 79.8428, 120, 150m),
        new(2, "Liberty Plaza Parking", "Kollupitiya", 6.9111, 79.8514, 80, 200m),
        new(3, "Moratuwa Town Parking", "Moratuwa", 6.7951, 79.9009, 50, 100m)
    };

    [HttpGet]
    public ActionResult<List<ParkingLocation>> GetParkingLocations()
    {
        return Ok(parkingLocations);
    }
}