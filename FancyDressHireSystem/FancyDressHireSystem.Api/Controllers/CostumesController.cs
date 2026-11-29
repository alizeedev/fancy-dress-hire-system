using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Api.Controllers;

[ApiController]
[Route("api/costumes")]
[Authorize]  // only logged-in users 
public class CostumesController : ControllerBase
{
    private readonly CostumeRepository _costumes; 

    public CostumesController(CostumeRepository costumes)
    {
        _costumes = costumes;                   
    }

    // GET /api/costumes – every costume from the database
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        Costume[] costumes = await _costumes.GetAllAsync(); 
        return Ok(costumes);
    }
}