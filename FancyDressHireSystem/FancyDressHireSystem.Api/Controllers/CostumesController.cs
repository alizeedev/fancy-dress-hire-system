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
    private readonly IWebHostEnvironment _env;

    public CostumesController(CostumeRepository costumes,HashTable<Costume> costumeTable,IWebHostEnvironment env)
    {
        _costumes = costumes;
        _costumeTable = costumeTable;
        _env = env;
        
        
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

    private const string DatabaseDownMessage = "Database is not available";

    ///<summary>
    ///POST/api/costumes (adds a new costume)
    ///</summary>
    ///<returns>201 with the costume, 400 for bad details, 409 is the ID already exists or  500 if database is down</returns>
    [Authorize(Roles = "Admin")] //only admin can add
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CostumeRequest request)
    {
        try
        {
            Costume costume = BuildCostume(request.CostumeId, request);
            await _costumes.InsertAsync(costume);

            //keep the hash table in step with the database
            if (_costumeTable.Search(costume.CostumeId) != null)
                _costumeTable.Remove(costume.CostumeId);
            _costumeTable.Add(costume.CostumeId, costume);

            return StatusCode(201, costume);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message == DatabaseDownMessage)
                return StatusCode(500, new { error = DatabaseDownMessage });
            return Conflict(new { error = ex.Message }); //Id already exists
        }
    }

    ///<summary>
    ///PUT/api/costumes/{id} edits an existing costume
    ///</summary>
    ///<returns>
    ///200 with the costume, 400 for bad details, 404 if not found, 500 if database is down.</returns>
    [Authorize(Roles = "Admin")] //only admin can edit
    [HttpPut("{id}")]
    public async Task<IActionResult> Edit(string id, [FromBody] CostumeRequest request)
    {
        try
        {
            //the Id in the URL wins so the body cannot change which costume is edited
            Costume costume = BuildCostume(id, request);
            bool updated = await _costumes.UpdateAsync(costume);
            if (!updated)
                return NotFound(new { error = $"Costume {id} not found" });

            //replace the old copy in hashtable
            _costumeTable.Remove(costume.CostumeId);
            _costumeTable.Add(costume.CostumeId, costume);

            return Ok(costume);

        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = DatabaseDownMessage });
        }
    }
    ///<summary>
    ///DELETE/api/costume/{id} , deletes a costume that has no rentals
    ///</summary>
    ///<returns>200 if deleted, 404 if not found, 409 if it has rentals, 500 if database is down</returns>

    [Authorize(Roles = "Admin")] //only admin can delete
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            bool deleted = await _costumes.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { error = $"Costume {id} not found" });
            _costumeTable.Remove(id);
            return Ok(new { costumeId = id });

        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message == DatabaseDownMessage)
                return StatusCode(500, new { error = DatabaseDownMessage });
            return Conflict(new { error = ex.Message }); //has rentals, cant delete
        }
    }
    
    private const long MaxImageBytes = 2 * 1024 * 1024;   // 2 MB

    ///<summary>
    ///POST /api/costumes/{id}/image uploads the costume's PNG photo
    ///</summary>
    ///<returns>200 with the url, 400 for a bad file, 404 if the costume does not exist</returns>
    [Authorize(Roles = "Admin")]                 
    [HttpPost("{id}/image")]                          
    public async Task<IActionResult> UploadImage(string id, IFormFile? file)
    {
        // costume must exist (fast check in the hash table)
        if (_costumeTable.Search(id) == null)
            return NotFound(new { error = $"Costume {id} not found" });

        if (file == null || file.Length == 0)          
            return BadRequest(new { error = "No image was sent" });

        if (file.Length > MaxImageBytes)
            return BadRequest(new { error = "Image must be 2 MB or smaller" });

        if (file.ContentType != "image/png")             
            return BadRequest(new { error = "Only PNG images are allowed" });

        // save into wwwroot/images/costumes as <id>.png (same name the pages load)
        string folder = Path.Combine(_env.WebRootPath, "images", "costumes");   
        Directory.CreateDirectory(folder);                                         

        string path = Path.Combine(folder, id + ".png");              

        await using (FileStream stream = new FileStream(path, FileMode.Create))   
        {
            await file.CopyToAsync(stream);                                    
        }

        return Ok(new { url = "/images/costumes/" + id + ".png" }); 
    }

    ///<summary>
    ///Builds a costume form the form data. The costume class checks every field
    ///and throws ArgumentException if anything is wrong
    ///</summary>
    private static Costume BuildCostume(string? costumeId, CostumeRequest request)
    {
        return new Costume(
            costumeId ?? "",
            request.CostumeName ?? "",
            request.Category ?? "",
            request.Era ?? "",
            request.Size ?? "",
            request.DailyHirePrice ?? 0,
            request.TotalQuantity ?? 0,
            request.AvailableQuantity ?? 0);
            
    }
}
///<summary>
///The JSON body sent by the costume Add/Edit form</summary>
public class CostumeRequest
{
    ///<summary>Costume Id  ( used to add; edit uses the URL)</summary>
    public string? CostumeId { get; set; }
    ///<summary>Display name</summary>
    public string? CostumeName { get; set; }

    ///<summary>Royal, hsitorical, masquerade</summary>
    public string? Category { get; set; }

    ///<summary>Time period</summary>
    public string? Era { get; set; }

    ///<summary>XS,S,M,L,XL,XXL</summary>
    public string? Size { get; set; }

    ///<summary>
    ///Price per day</summary>
    public decimal? DailyHirePrice { get; set; }

    ///<summary>Units owned</summary>
    public int? TotalQuantity { get; set; }

    ///<summary>Units available now (0 to TotalQuantity)</summary>
    public int? AvailableQuantity { get; set; }


}