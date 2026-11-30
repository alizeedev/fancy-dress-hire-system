using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Api.Controllers;

[ApiController]
[Route("/api/dashboard")]                          
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly CostumeRepository _costumes;
    private readonly RentalRepository _rentals;
    private readonly CustomerRepository _customers;            

    public DashboardController(CostumeRepository costumes, RentalRepository rentals, CustomerRepository customers)
    {
        _costumes = costumes;
        _rentals = rentals;
        _customers = customers;                        
    }

    // GET /api/dashboard/stats 
    [HttpGet("stats")]                                     
    public async Task<IActionResult> GetStats()
    {
        Costume[] costumes = await _costumes.GetAllAsync();
        Rental[] active = await _rentals.GetActiveAsync();         
        Rental[] overdue = await _rentals.GetOverdueAsync();
        var recent = await _rentals.GetRecentAsync(5);
        var customers = await _customers.GetAllAsync();

        int totalPieces = 0;
        int availablePieces = 0;
        foreach (Costume costume in costumes)
        {
            totalPieces += costume.TotalQuantity;                 
            availablePieces += costume.AvailableQuantity;
        }
        
        object[] rows = new object[recent.Length];

        for (int i = 0; i < recent.Length; i++)
        {
            Rental rental = recent[i];

            string costumeName = "Unknown";
            foreach (Costume costume in costumes)
            {
                if (costume.CostumeId == rental.CostumeId)
                {
                    costumeName = costume.CostumeName;
                }
            }

            string customerName = "Unknown";
            foreach (Customer customer in customers)
            {
                if (customer.CustomerId == rental.CustomerId)
                {
                    customerName = customer.FullName;
                }
            }
            string status;
            if (rental.IsReturned)                 
            {
                status = "Returned";
            }
            else if (rental.IsOverdue)            
            {
                status = "Overdue";
            }
            else
            {
                status = "On Hire";
            }

            rows[i] = new                 
            {
                customerName,
                costumeName,
                dueDate = rental.DueDate.ToString("yyyy-MM-dd"),
                status
            };
        }

        return Ok(new
        {
            totalCostumes = totalPieces,
            available = availablePieces,
            onHire = active.Length,
            overdue = overdue.Length,
            recentRentals = rows
        });
        
    }

    
}