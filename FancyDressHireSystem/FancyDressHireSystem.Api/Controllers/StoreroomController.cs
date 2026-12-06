using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Models;
using FancyDressHireSystem.Core.Services;

namespace FancyDressHireSystem.Api.Controllers;

///<summary>
///Shortest walking route from the counter to a costume's rack (Dijkstra in RouteFinder).</summary>
[ApiController]
[Route("/api/costumes")]
[Authorize]
public class StoreroomController : ControllerBase
{
    private readonly RouteFinder _routes;

    public StoreroomController(RouteFinder routes)
    {
        _routes = routes;
    }

    ///<summary>
    ///GET /api/costumes/{id}/route - shortest walk from the counter to the costume's rack.
    ///</summary>
    ///<returns>200 with the path and metres, 404 if the costume or route is not found, 500 if the database is down.</returns>
    [HttpGet("{id}/route")]
    public async Task<IActionResult> GetRoute(string id)
    {
        try
        {
            RouteResult? route = await _routes.FindRouteAsync(id);
            if (route == null)
                return NotFound(new { error = $"Costume {id} not found" });
            if (route.Path.Length == 0)
                return NotFound(new { error = $"No walkable route to costume {id}" });

            return Ok(new { costumeId = id, location = route.Location, path = route.Path, metres = route.Metres });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }
    }
}