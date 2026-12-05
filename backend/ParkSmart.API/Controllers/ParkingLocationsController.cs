using Microsoft.AspNetCore.Mvc;
using ParkSmart.API.DTOs;
using ParkSmart.API.Services;

namespace ParkSmart.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParkingLocationsController : ControllerBase
{
    private readonly ParkingService _parkingService;

    public ParkingLocationsController(ParkingService parkingService)
    {
        _parkingService = parkingService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ParkingLocationDto>>> GetParkingLocations(
        CancellationToken cancellationToken)
    {
        return Ok(await _parkingService.GetAllAsync(cancellationToken));
    }

[HttpGet("search")]
public async Task<ActionResult<List<ParkingLocationDto>>> SearchParkingLocations(
    [FromQuery] string searchTerm,
    CancellationToken cancellationToken)
{
    if (string.IsNullOrWhiteSpace(searchTerm))
    {
        return BadRequest("Search term is required.");
    }

    var results = await _parkingService.SearchAsync(
        searchTerm, cancellationToken);

    return Ok(results);
}

}