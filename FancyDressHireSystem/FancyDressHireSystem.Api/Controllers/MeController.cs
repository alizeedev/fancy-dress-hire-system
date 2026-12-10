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
                Costume? costume = _costumeTable.Search(rental.CostumeId);
                rows[i] = new
                {
                    rentalId = rental.RentalId,
                    costumeName = costume?.CostumeName ?? "Unknown",
                    startDate = rental.StartDate.ToString("yyyy-MM-dd"),
                    dueDate = rental.DueDate.ToString("yyyy-MM-dd"),
                    status = rental.IsReturned ? "Returned" : rental.IsOverdue ? "Overdue" : "On Hire",
                    totalCost = rental.TotalCost,
                    dailyHirePrice = costume?.DailyHirePrice ?? 0,
                    returnDate = rental.ReturnDate?.ToString("yyyy-MM-dd"),
                    lateFee = rental.LateFee

                };
            }
            return Ok(rows);

        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }
    }

    ///<summary>
    ///GET /api/me/stats - the logged-in customer's own dashboard numbers
    ///</summary>
    ///<returns>200 with counts (0 if none) and their 5 most recent rentals, 403 if the
    ///login has no customer, or 500 if the database is down.</returns>
    [HttpGet("stats")]
    public async Task<IActionResult> MyStats()
    {
        string? customerId = User.FindFirst(AuthController.CustomerIdClaim)?.Value;
        if (string.IsNullOrEmpty(customerId))
            return StatusCode(403, new { error = "This login is not linked to a customer" });
        try
        {
            Rental[] rentals = await _rentals.GetByCustomerAsync(customerId);   // newest first
            int onHire = 0, overdue = 0, returned = 0;
            foreach (Rental rental in rentals)
            {
                if (rental.IsReturned) returned++;
                else if (rental.IsOverdue) overdue++;
                else onHire++;
            }
            // The 5 most recent, in the same shape as /api/me/rentals
            int recentCount = Math.Min(5, rentals.Length);
            object[] recent = new object[recentCount];
            for (int i = 0; i < recentCount; i++)
            {
                Rental rental = rentals[i];
                recent[i] = new
                {
                    rentalId = rental.RentalId,
                    costumeName = _costumeTable.Search(rental.CostumeId)?.CostumeName ?? "Unknown",
                    dueDate = rental.DueDate.ToString("yyyy-MM-dd"),
                    status = rental.IsReturned ? "Returned" : rental.IsOverdue ? "Overdue" : "On Hire"
                };
            }
            return Ok(new { onHire, overdue, returned, recentRentals = recent });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }
    }
}
