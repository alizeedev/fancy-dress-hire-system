using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.Models;
using FancyDressHireSystem.Core.Services;


namespace FancyDressHireSystem.Api.Controllers;

///<summary>
///API endpoints for rentals</summary>
[ApiController]
[Route("/api/rentals")]
[Authorize]
public class RentalsController : ControllerBase
{
    private readonly RentalRepository _rentals;
    private readonly CostumeRepository _costumes;
    private readonly CustomerRepository _customers;

    ///<summary>
    ///Creates the controller with the repositories it needs.</summary>
    
    public RentalsController(RentalRepository rentals, CostumeRepository costumes, CustomerRepository customers)
    {
        _rentals = rentals;
        _costumes = costumes;
        _customers = customers;
    }

    ///<summary>
    ///GET/api/rentals - every rental not returned yet, with customer and costume names
    ///</summary>
    ///<returns> 200 with list of rentals or 500 is database is down.</returns>
    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        try
        {
            Rental[] active = await _rentals.GetActiveAsync();
            Costume[] costumes = await _costumes.GetAllAsync();
            Customer[] customers = await _customers.GetAllAsync();

            object[] rows = new object[active.Length];
            for (int i=0; i < active.Length; i++)
            {
                Rental rental = active[i];
                rows[i] = new
                {
                    rentalId = rental.RentalId,
                    customerName = FindCustomerName(customers, rental.CustomerId),
                    costumeName = FindCostumeName(costumes, rental.CostumeId),
                    dueDate = rental.DueDate.ToString("yyyy-MM-dd"),
                    status = rental.IsOverdue ? "Overdue" : "On Hire"

                };
            }

            return Ok(rows);
        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }
    }

    /// <summary>
    /// POST /api/rentals/{id}/return - returns a costume and works out any late fee.
    /// </summary>
    /// <returns>200 with the late fee, 400 if already returned, 404 if not found, or 500 if the database is down.</returns>
    [HttpPost("{id}/return")]
    public async Task<IActionResult> Return(string id)
    {
        try
        {
            Rental? rental = await _rentals.GetByIdAsync(id);
            if (rental == null)
                return NotFound(new { error = $"Rental {id} not found" });
            if (rental.IsReturned)
                return BadRequest(new { error = $"Rental {id} has already been returned" });

            Costume? costume = await _costumes.GetByIdAsync(rental.CostumeId);
            if (costume == null)
                return NotFound(new { error = $"Costume {rental.CostumeId} not found" });

            DateTime today = DateTime.Today;
            decimal lateFee = LateFeeCalculator.Calculate(costume.DailyHirePrice, rental.DueDate, today);

            bool returned = await _rentals.ReturnRentalAsync(id, rental.CostumeId, today, lateFee);
            if (!returned)
                return BadRequest(new { error = $"Rental {id} has already been returned" });

            return Ok(new { rentalId = id, lateFee });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }
    }


    ///<summary>
    ///Finds a costume's name from its ID, or "Unknown" if it is not in the array.
    ///</summary>
    private static string FindCostumeName(Costume[] costumes, string costumeId)
    {
        foreach (Costume costume in costumes)
        {
            if (costume.CostumeId == costumeId)
                return costume.CostumeName;
        }
        return "Unknown";

    }

    ///<summary>
    ///Finds a customer's full name from their Id or "Unknown" is it is not in the array.
    ///</summary>
    private static string FindCustomerName(Customer[] customers, string customerId)
    {
        foreach(Customer customer in customers)
        {
            if (customer.CustomerId == customerId)
                return customer.FullName;
        }
        return "Unknown";
    }
}
