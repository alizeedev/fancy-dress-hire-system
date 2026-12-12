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
    [KernelFunction("get_my_receipt")]
    [Description("Gets receipts for the logged-in customer's own rentals. Give a rental ID (e.g. R012) for one receipt, or leave it empty for all of them")]
    public async Task<string> GetMyReceiptAsync(
        [Description("The rental ID, e.g. R012. Leave empty for all their receipts")] string rentalId = "")
    {
        // no ID: every receipt for this customer
        if (string.IsNullOrWhiteSpace(rentalId))
        {
            Rental[] mine = await _rentals.GetByCustomerAsync(_customerId);
            if (mine.Length == 0)
                return "You do not have any reservations yet";

            string all = "";
            foreach (Rental r in mine)
                all += BuildReceipt(r) + " ";
            return all;
        }

        // one ID: check it is really theirs
        Rental? rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null || rental.CustomerId != _customerId)
            return "I couldn't find rental " + rentalId + " on your account";

        return BuildReceipt(rental);
    }

    // one receipt as text, shared by both cases above
    private string BuildReceipt(Rental rental)
    {
        Costume? costume = _costumeTable.Search(rental.CostumeId);
        string name = costume?.CostumeName ?? "Unknown";

        string reply = "Receipt for " + rental.RentalId + ": " + name +
                       ", hired " + rental.StartDate.ToString("d MMM") +
                       ", due back " + rental.DueDate.ToString("d MMM") +
                       ". Total Rs " + rental.TotalCost.ToString("#,0");

        if (rental.LateFee > 0)
            reply += ". Late fee Rs " + rental.LateFee.ToString("#,0") + (rental.LateFeePaid ? " (paid)" : " (unpaid)");

        return reply + ".";
    }
}