using Microsoft.AspNetCore.Mvc;
using TimeNPlace.Components.Map;
using TimeNPlace.Services;

namespace TimeNPlace.Controllers;

public class GeocodingController : Controller
{
    private readonly GeocodingService _service;

    public GeocodingController(GeocodingService service)
    {
        _service = service;
    }

    [HttpGet]
    [Route("api/geocoding")]
    public async Task<IActionResult> GetForwardGeocodingResultsAsync(string query, MapContainer.MapCoordinates currentCenter)
    {
        var result = await _service.GetForwardGeocodingResultsAsync(query, currentCenter);
        return Ok(result);
    }
}