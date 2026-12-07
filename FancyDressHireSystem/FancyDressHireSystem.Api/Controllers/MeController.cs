using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Api.Controllers;

/// <summary>
/// Endpoints about the logged-in customer. The customer is always taken from the
/// login cookie, never from the request, so customers can only see their own data.
/// </summary>
[ApiController]
[Route("/api/me")]
[Authorize(Roles = "Customer")]
public class MeController : ControllerBase
{
    private readonly RentalRepository _rentals;
    private readonly HashTable<Costume> _costumeTable;

    ///<summary>
    ///Creates the controller with what it needs.
    ///</summary>
    public MeController(RentalRepository rentals, HashTable<Costume> costumeTable)
    {
        _rentals = rentals;
        _costumeTable = costumeTable;
    }

    ///<summary>
    ///GET /api/me/rentals , the logged in customer's own rentals, newest first
    ///</summary>
    ///<returns>200 with their rentals, 403 if the login has no customer, or 500 if the database is down</returns>
    [HttpGet("rentals")]
    public async Task<IActionResult> MyRentals()
    {
        // Who is this? Read it from the signed login cookie (set at login)
        string? customerId = User.FindFirst(AuthController.CustomerIdClaim)?.Value;
        if (string.IsNullOrEmpty(customerId))
            return StatusCode(403, new { error = "This login is not linked to a customer" });
        try
        {
            Rental[] rentals = await _rentals.GetByCustomerAsync(customerId);
            object[] rows = new object[rentals.Length];
            for (int i = 0; i < rentals.Length; i++)
            {
                Rental rental = rentals[i];
                rows[i] = new
                {
                    rentalId = rental.RentalId,
                    costumeName = _costumeTable.Search(rental.CostumeId)?.CostumeName ?? "Unknown",
                    startDate = rental.StartDate.ToString("yyyy-MM-dd"),
                    dueDate = rental.DueDate.ToString("yyyy-MM-dd"),
                    status = rental.IsReturned ? "Returned" : rental.IsOverdue ? "Overdue" : "On Hire",
                    totalCost = rental.TotalCost

                };
            }
            return Ok(rows);

        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }

    }
}
