using System.ComponentModel;
using Microsoft.SemanticKernel;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.Models;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Services;

namespace FancyDressHireSystem.Api.Agent;

///<summary>
///Read-only tools the AI assistant can call to look up rentals and costumes
/// </summary>
public class RentalTools
{
    private readonly RentalRepository _rentals;
    private readonly HashTable<Costume> _costumeTable;
    private readonly HashTable<Customer> _customerTable;
    
    public RentalTools(RentalRepository rentals , HashTable<Costume> costumeTable, HashTable<Customer> customerTable)
    {
        _rentals = rentals;
        _costumeTable = costumeTable;
        _customerTable = customerTable;
    }

    [KernelFunction("get_rental")]
    [Description("Gets one rental by its ID, for example R007")]
    public async Task<Rental?> GetRentalAsync(
        [Description("The rental ID, for example R007")] string rentalId)
    {
        return await _rentals.GetByIdAsync(rentalId);
    }
    
    [KernelFunction("get_overdue_rentals")]
    [Description("Gets every rental that is past its due date and has not been returned yet, with costume and customer names")]
    public async Task<object[]> GetOverdueRentalsAsync()
    {
        Rental[] overdue = await _rentals.GetOverdueAsync();
        object[] rows = new object[overdue.Length];
        for (int i = 0; i < overdue.Length; i++)
        {
            Rental rental = overdue[i];
            Costume? costume = _costumeTable.Search(rental.CostumeId);
            Customer? customer = _customerTable.Search(rental.CustomerId);
            rows[i] = new
            {
                rentalId = rental.RentalId,
                costumeName = costume?.CostumeName ?? "Unknown",
                customerName = customer?.FullName ?? "Unknown",
                dueDate = rental.DueDate.ToString("yyyy-MM-dd")
            };
        }
        return rows;
    }
    [KernelFunction("calculate_late_fee")]
    [Description("Works out the late fee in Mauritian rupees (Rs) for a rental if it is returned today")]
    public async Task<decimal?> CalculateLateFeeAsync(
        [Description("The rental ID, for example R007")] string rentalId)
    {
        Rental? rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null) return null;

        Costume? costume = _costumeTable.Search(rental.CostumeId);
        if (costume == null) return null;

        return LateFeeCalculator.Calculate(costume.DailyHirePrice, rental.DueDate, DateTime.Today);
    }
    
    [KernelFunction("get_available_costumes")]
    [Description("Gets every costume that has at least one copy free to hire right now, with its daily price in Rs")]
    public Costume[] GetAvailableCostumes()
    {
        return _costumeTable.FindAll(c => c.IsAvailable);
    }
}