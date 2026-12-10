using System.ComponentModel;
using Microsoft.SemanticKernel;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.Models;
using FancyDressHireSystem.Core.DataStructures;

namespace FancyDressHireSystem.Api.Agent;

///<summary>
///Tools for the logged-in customer. The customer comes from the login cookie, never from the AI.
///</summary>
public class CustomerTools
{
    private readonly string _customerId;
    private readonly RentalRepository _rentals;
    private readonly HashTable<Costume> _costumeTable;

    public CustomerTools(string customerId, RentalRepository rentals, HashTable<Costume> costumeTable)
    {
        _customerId = customerId;
        _rentals = rentals;
        _costumeTable = costumeTable;
    }

    [KernelFunction("remind_my_return")]
    [Description("Lists the logged-in customer's own costumes that are still on hire, with their due dates")]
    public async Task<string> RemindMyReturnAsync()
    {
        Rental[] rentals = await _rentals.GetByCustomerAsync(_customerId);
        string reply = "";
        int count = 0;
        foreach (Rental rental in rentals)
        {
            if (rental.IsReturned) continue;                       // skip returned ones
            Costume? costume = _costumeTable.Search(rental.CostumeId);
            string name = costume?.CostumeName ?? "Unknown";
            reply += name + " (" + rental.RentalId + ") is due back " + rental.DueDate.ToString("d MMM");
            if (rental.IsOverdue) reply += ", it's overdue";
            reply += ". ";
            count++;
        }
        if (count == 0)
            return "You do not have any costumes on hire";
        return reply;
    }
}