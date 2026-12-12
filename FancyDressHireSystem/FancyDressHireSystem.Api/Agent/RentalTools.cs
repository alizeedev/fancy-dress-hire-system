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
    private readonly RouteFinder _routes;
    
    public RentalTools(RentalRepository rentals , HashTable<Costume> costumeTable, HashTable<Customer> customerTable, RouteFinder routes)
    {
        _rentals = rentals;
        _costumeTable = costumeTable;
        _customerTable = customerTable;
        _routes = routes;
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
    [Description("Works out the late fee in Rs if a rental is returned today, with the garment, guest, due date and days late")]
    public async Task<string> CalculateLateFeeAsync(
        [Description("The rental ID, for example R007")] string rentalId)
    {
        Rental? rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null)
            return "Rental " + rentalId + " was not found";
        if (rental.IsReturned)
            return "Rental " + rentalId + " was already returned on " + rental.ReturnDate?.ToString("d MMM") +
                   ". No late fee is due and nothing more needs doing for it: do not offer a return or a reminder";

        Costume? costume = _costumeTable.Search(rental.CostumeId);
        if (costume == null)
            return "Costume " + rental.CostumeId + " was not found";
        Customer? customer = _customerTable.Search(rental.CustomerId);
        string guest = customer?.FullName ?? "Unknown";

        int daysLate = (DateTime.Today - rental.DueDate).Days;
        if (daysLate < 0)
            daysLate = 0;

        decimal lateFee = LateFeeCalculator.Calculate(costume.DailyHirePrice, rental.DueDate, DateTime.Today);

        return rentalId + " (" + costume.CostumeName + ", " + guest + ") was due " +
               rental.DueDate.ToString("d MMM") + ", " + daysLate + " days late. Late fee: Rs " + lateFee;
    }
    
    [KernelFunction("get_receipt")]
    [Description("Gets the receipt for any rental by its ID (e.g. R008), with guest, garment, dates, total and late fee")]
    public async Task<string> GetReceiptAsync(
        [Description("The rental ID, e.g. R008")] string rentalId)
    {
        Rental? rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null)
            return "Rental " + rentalId + " not found";

        string costume = _costumeTable.Search(rental.CostumeId)?.CostumeName ?? "Unknown";
        string guest = _customerTable.Search(rental.CustomerId)?.FullName ?? "Unknown";

        string reply = "Receipt for " + rental.RentalId + ": " + costume + " hired by " + guest +
                       ", " + rental.StartDate.ToString("d MMM") + " to " + rental.DueDate.ToString("d MMM") +
                       ". Total Rs " + rental.TotalCost.ToString("#,0");

        if (rental.ReturnDate != null)
            reply += ". Returned " + rental.ReturnDate.Value.ToString("d MMM");
        if (rental.LateFee > 0)
            reply += ". Late fee Rs " + rental.LateFee.ToString("#,0") + (rental.LateFeePaid ? " (paid)" : " (unpaid)");

        return reply + ".";
    }
    
    [KernelFunction("get_available_costumes")]
    [Description("Gets every costume that has at least one copy free to hire right now, with its daily price in Rs")]
    public object[] GetAvailableCostumes()
    {
        Costume[] available = _costumeTable.FindAll(c => c.IsAvailable);

        object[] rows = new object[available.Length];
        for (int i = 0; i < available.Length; i++)
        {
            Costume costume = available[i];
            rows[i] = new
            {
                id = costume.CostumeId,
                name = costume.CostumeName,
                available = costume.AvailableQuantity,
                price = costume.DailyHirePrice
            };
        }
        return rows;
    }
 
    
    [KernelFunction("find_costume_route")]
    [Description("Finds which rack a costume is kept on and the shortest walking route from the counter to it, in metres")]
    public async Task<string> FindCostumeRouteAsync(
        [Description("The costume ID, for example GA015")] string costumeId)
    {
        RouteResult? route = await _routes.FindRouteAsync(costumeId);
        if (route == null)
            return "Costume " + costumeId + " was not found";
        if (route.Path.Length == 0)
            return "There is no walkable route to costume " + costumeId;

        Costume? costume = _costumeTable.Search(costumeId);
        string name = costume?.CostumeName ?? costumeId;

        return costumeId + " (" + name + ") is on " + route.Location +
               ". Shortest route: " + string.Join(" → ", route.Path) +
               ", " + route.Metres + " metres";
    }
    
    

}