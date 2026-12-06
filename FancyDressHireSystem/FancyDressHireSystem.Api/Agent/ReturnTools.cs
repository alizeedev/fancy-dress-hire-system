using System.ComponentModel;
using Microsoft.SemanticKernel;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.Models;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Services;

namespace FancyDressHireSystem.Api.Agent;

///<summary>
///Action tools: prepare a return or a calendar reminder but save nothing. The user clicks Confirm / Add to calendar.
/// </summary>
public class ReturnTools
{
    private readonly RentalRepository _rentals;
    private readonly HashTable<Costume> _costumeTable;

    // The "note" ChatController reads after the AI finishes
    public string? ConfirmRentalId { get; private set; }
    public decimal ConfirmLateFee { get; private set; }
    public string? ReminderRentalId { get; private set; }

    public ReturnTools(RentalRepository rentals, HashTable<Costume> costumeTable)
    {
        _rentals = rentals;
        _costumeTable = costumeTable;
    }

    [KernelFunction("process_return")]
    [Description(
        "Prepares a costume return and works out the late fee. Does NOT save anything: the user must click Confirm to finish the return")]
    public async Task<string> ProcessReturnAsync(
        [Description("The rental ID, for example R007")]
        string rentalId)
    {
        Rental? rental = await _rentals.GetByIdAsync(rentalId); 
        if (rental == null)
            return "Rental " + rentalId + " was not found";

        if (rental.IsReturned) 
            return "Rental " + rentalId + " has already been returned";

        if (DateTime.Today < rental.StartDate)
            return "Rental " + rentalId + " has not started yet";

        Costume? costume = _costumeTable.Search(rental.CostumeId);
        if (costume == null)
            return "Costume " + rental.CostumeId + " was not found";

        decimal lateFee = LateFeeCalculator.Calculate(costume.DailyHirePrice, rental.DueDate, DateTime.Today);

        
        ConfirmRentalId = rentalId; 
        ConfirmLateFee = lateFee; 
        

        return "Ready to return " + rentalId + " (" + costume.CostumeName + "). Late fee: Rs " + lateFee +
               ". Tell the user to click Confirm to finish the return";
    }
    
    [KernelFunction("add_return_reminder")]
    [Description("Prepares a calendar reminder (.ics file) for a rental's due date. Does NOT change the rental: the user clicks Add to calendar")]
    public async Task<string> AddReturnReminderAsync(
        [Description("The rental ID, for example R010")]
        string rentalId)
    {
        Rental? rental = await _rentals.GetByIdAsync(rentalId);
        if (rental == null)
            return "Rental " + rentalId + " was not found";

        if (rental.IsReturned)
            return "Rental " + rentalId + " has already been returned, so no reminder is needed";

        ReminderRentalId = rental.RentalId;

        return "Reminder ready for " + rental.RentalId + ", due back on " + rental.DueDate.ToString("d MMMM yyyy") +
               ". Tell the user to click Add to calendar";
    }
    
}
    

