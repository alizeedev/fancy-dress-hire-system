using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Api.Controllers;

[ApiController]
[Route("/api/dashboard")]
[Authorize(Roles = "Admin")] //only admin
public class DashboardController : ControllerBase
{
    
    private readonly RentalRepository _rentals;
    private readonly HashTable<Costume> _costumeTable;
    private readonly HashTable<Customer> _customerTable;

    public DashboardController(RentalRepository rentals, HashTable<Costume> costumeTable, HashTable<Customer> customerTable)
    {
        _rentals = rentals;
        _costumeTable = costumeTable;
        _customerTable = customerTable;
    }

    // GET /api/dashboard/stats 
    [HttpGet("stats")]                                     
    public async Task<IActionResult> GetStats()
    {
        Costume[] costumes = _costumeTable.GetAll();
        Rental[] active = await _rentals.GetActiveAsync();         
        Rental[] overdue = await _rentals.GetOverdueAsync();
        var recent = await _rentals.GetRecentAsync(5);
       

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
            Costume? costume = _costumeTable.Search(rental.CostumeId);
            if (costume != null)
            {
                costumeName = costume.CostumeName;
            }

            string customerName = "Unknown";
            Customer? customer = _customerTable.Search(rental.CustomerId);
            if (customer != null)
            {
                customerName = customer.FullName;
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