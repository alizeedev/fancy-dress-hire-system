using System.ComponentModel;
using Microsoft.SemanticKernel;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Api.Agent;

///<summary>
///Read-only tools the AI assistant can call to look up rentals</summary>
public class RentalTools
{
    private readonly RentalRepository _rentals;

    public RentalTools(RentalRepository rentals)
    {
        _rentals = rentals;
    }

    [KernelFunction("get_overdue_rentals")]
    [Description("Gets every rental that is past its due date and has not been returned yet")]
    public async Task<Rental[]> GetOverdueRentalsAsync()
    {
        return await _rentals.GetOverdueAsync();
    }
    
    [KernelFunction("get_rental")]
    [Description("Gets one rental by its ID, for example R007")]
    public async Task<Rental?> GetRentalAsync(
        [Description("The rental ID, for example R007")] string rentalId)
    {
        return await _rentals.GetByIdAsync(rentalId);
    }
}