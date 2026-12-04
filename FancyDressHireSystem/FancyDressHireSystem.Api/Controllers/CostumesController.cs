using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.Models;
using FancyDressHireSystem.Core.DataStructures;

namespace FancyDressHireSystem.Api.Controllers;

[ApiController]
[Route("api/costumes")]
[Authorize]  // only logged-in users 
public class CostumesController : ControllerBase
{
    private readonly CostumeRepository _costumes; 
    private readonly HashTable<Costume> _costumeTable;

    public CostumesController(CostumeRepository costumes,HashTable<Costume> costumeTable)
    {
        _costumes = costumes;
        _costumeTable = costumeTable;
        
    }

    // GET /api/costumes – every costume from the database, or the HashTable copy if the database is down
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            Costume[] costumes = await _costumes.GetAllAsync();
            return Ok(costumes);
        }
        catch (InvalidOperationException)
        {
            // DB down: serve the copy loaded at startup
            Costume[] backup = _costumeTable.GetAll();
            return Ok(backup);
        }
    }
}