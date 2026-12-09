using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.DataStructures;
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
    private readonly HashTable<Costume> _costumeTable;
    private readonly HashTable<Customer> _customerTable;
    private readonly HashTable <Rental> _rentalTable;

    ///<summary>
    ///Creates the controller with the repositories and HashTables it needs.</summary>
    
    public RentalsController(RentalRepository rentals, CostumeRepository costumes, HashTable<Costume> costumeTable, HashTable<Customer> customerTable,  HashTable <Rental> rentalTable)
    {
        _rentals = rentals;
        _costumes = costumes;
        _costumeTable = costumeTable;
        _customerTable = customerTable;
        _rentalTable = rentalTable;
    }

    ///<summary>
    ///GET/api/rentals - every rental not returned yet, with customer and costume names
    ///</summary>
    ///<returns>200 with the list; if the database is down, the HashTable copy is used.</returns>
    [Authorize(Roles = "Admin")] //only admin can view
    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        Rental[] active;
        try
        {
            active = await _rentals.GetActiveAsync();
        }
        catch (InvalidOperationException)
        {
            // DB down: use the copy loaded at startup
            active = _rentalTable.FindAll(r => !r.IsReturned);
        }

        object[] rows = new object[active.Length];
        for (int i=0; i < active.Length; i++)
        {
            Rental rental = active[i];
            rows[i] = new
            {
                rentalId = rental.RentalId,
                customerName = FindCustomerName(rental.CustomerId),
                costumeName = FindCostumeName(rental.CostumeId),
                dueDate = rental.DueDate.ToString("yyyy-MM-dd"),
                startDate = rental.StartDate.ToString("yyyy-MM-dd"),
                totalCost = rental.TotalCost,
                status = rental.IsOverdue ? "Overdue" : "On Hire"

            };
        }

        return Ok(rows);
        
    }
    
    ///<summary>
    ///GET /api/rentals/receipts - every rental (returned or not) with what a receipt needs, newest first
    ///</summary>
    ///<returns>200 with the list; if the database is down, the HashTable copy is used.</returns>
    [Authorize(Roles = "Admin")]
    [HttpGet("receipts")]
    public async Task<IActionResult> GetReceipts()
    {
        Rental[] all;
        try
        {
            all = await _rentals.GetAllAsync();              
        }
        catch (InvalidOperationException)
        {
            // DB down: use the copy loaded at startup
            all = _rentalTable.GetAll();                
        }

        object[] rows = new object[all.Length];
        for (int i = 0; i < all.Length; i++)
        {
            Rental rental = all[i];                  
            rows[i] = new
            {
                rentalId = rental.RentalId,
                customerName = FindCustomerName(rental.CustomerId),
                costumeName = FindCostumeName(rental.CostumeId),
                dailyHirePrice = _costumeTable.Search(rental.CostumeId)?.DailyHirePrice,
                startDate = rental.StartDate.ToString("yyyy-MM-dd"),
                dueDate = rental.DueDate.ToString("yyyy-MM-dd"),
                returnDate = rental.ReturnDate?.ToString("yyyy-MM-dd"),   
                totalCost = rental.TotalCost,
                lateFee = rental.LateFee,
                status = rental.IsReturned ? "Returned" : rental.IsOverdue ? "Overdue" : "On Hire"
            };
        }

        return Ok(rows);
    }

    ///<summary>
    ///POST/api/rentals, hires a costume to a customer.
    ///</summary>
    ///<returns> 201 with the same rental ID and cost, 400 for bad input, 404 if customer or costume doesnt exist, 409 if the costume is fully hired
    ///500 if the database is down.</returns>
    [HttpPost]
    public async Task<IActionResult> Hire([FromBody] HireRequest request)
    {
        //who is the booking for?A customer always book for themselves(ID from login cookie)
        //an Admin book for whichever customer they chose in the form
        string? customerId = User.IsInRole("Customer")
            ? User.FindFirst(AuthController.CustomerIdClaim)?.Value
            : request.CustomerId;
        
        //check the input
        if (string.IsNullOrWhiteSpace(request.CostumeId) || string.IsNullOrWhiteSpace(customerId)
            || request.StartDate == null || request.DueDate == null)
            return BadRequest(new { error = "Costume, customer, start date and due date are all required" });

        DateTime startDate = request.StartDate.Value.Date;
        DateTime dueDate = request.DueDate.Value.Date;
        
        if (startDate < DateTime.Today)
            return BadRequest(new { error = "Start date cannot be in the past"});
        
        if (dueDate < startDate)
            return BadRequest(new { error = "Due date cannot be before the start date" });
        
        // find the costume and customer in the hash table(fast lookup)
        Costume? costume = _costumeTable.Search(request.CostumeId.Trim());
        if (costume == null)
            return NotFound(new { error = $"Costume {request.CostumeId} not found " });
        
        Customer? customer = _customerTable.Search(customerId.Trim());
        if (customer == null)
            return NotFound(new { error = $"Customer {customerId} not found " });
        if (!costume.IsAvailable)
            return Conflict(new {error = $"{costume.CostumeName} is fully hired and not available" });
        
        //work out the cost: days * daily hire price
        int days = (dueDate - startDate).Days;
        if (days < 1)
            days = 1;
        decimal totalCost = days * costume.DailyHirePrice;
        
        try
        {
            //save it: stock -1, new rental , all in one transaction
            string rentalId = await _rentals.GetNextIdAsync();
            Rental rental = new Rental(rentalId, costume.CostumeId, customer.CustomerId, startDate, dueDate, null, totalCost, 0, false);

            bool hired = await _rentals.HireRentalAsync(rental);
            if (!hired)
                return Conflict(new { error = $"{costume.CostumeName} is fully hired and not available" });
            _rentalTable.Add(rentalId, rental);

            //keep the hash table in step with the database
            if (costume.AvailableQuantity > 0)
                costume.AvailableQuantity = costume.AvailableQuantity - 1;
            return StatusCode(201, new { rentalId, totalCost });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }

    }
    ///<summary>
    ///GET /api/rentals/{id}/calendar, downloads a ics return reminder for the rental's due date
    ///</summary>
    ///<returns>The .ics file, 400 if already returned, 404 if not found, 500 if database is down.</returns>
    [HttpGet("{id}/calendar")]
    public async Task<IActionResult> GetCalendar(string id)
    {
        try
        {
            Rental? rental = await _rentals.GetByIdAsync(id);
            if (rental == null)
                return NotFound(new { error = $"Rental {id} not found" });

            //A customer may only get reminders for their own rentals
            if (User.IsInRole("Customer") &&
                rental.CustomerId != User.FindFirst(AuthController.CustomerIdClaim)?.Value)
                return NotFound(new { error = $"Rental {id} not found" });

            if (rental.IsReturned)
                return BadRequest(new { error = $"Rental {id} has already been returned." });

            string ics = CalendarService.BuildReturnReminder(
                rental.RentalId,
                FindCostumeName(rental.CostumeId),
                FindCustomerName(rental.CustomerId),
                rental.DueDate);
            byte[] fileBytes = System.Text.Encoding.UTF8.GetBytes(ics);
            return File(fileBytes, "text/calendar", $"{rental.RentalId}-return-reminder.ics");
        }
        catch(InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }
    }

    /// <summary>
    /// POST /api/rentals/{id}/return - returns a costume and works out any late fee.
    /// </summary>
    /// <returns>200 with the late fee, 400 if already returned, 404 if not found, or 500 if the database is down.</returns>
    [Authorize(Roles = "Admin")] //only admin can view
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
            if (DateTime.Today < rental.StartDate)
                return BadRequest(new { error = "This rental hasn't started yet" });

            Costume? costume = await _costumes.GetByIdAsync(rental.CostumeId);
            if (costume == null)
                return NotFound(new { error = $"Costume {rental.CostumeId} not found" });

            DateTime today = DateTime.Today;
            decimal lateFee = LateFeeCalculator.Calculate(costume.DailyHirePrice, rental.DueDate, today);

            bool returned = await _rentals.ReturnRentalAsync(id, rental.CostumeId, today, lateFee);
            if (!returned)
                return BadRequest(new { error = $"Rental {id} has already been returned" });

            //keep the hash table in step with database
            Costume? cached = _costumeTable.Search(rental.CostumeId);
            if (cached!= null && cached.AvailableQuantity < cached.TotalQuantity)
                cached.AvailableQuantity = cached.AvailableQuantity + 1;
            
            Rental? cachedRental = _rentalTable.Search(id);
            if (cachedRental != null)
            {
                cachedRental.ReturnDate = today;
                cachedRental.LateFee = lateFee;
            }

            return Ok(new { rentalId = id, lateFee });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }
    }


    ///<summary>
    ///Finds a costume's name from its ID, or "Unknown" if it is not in the hash table.
    ///</summary>
    private string FindCostumeName(string costumeId)
    {
        Costume? costume = _costumeTable.Search(costumeId);
        if (costume == null)
            return "Unknown";
        return costume.CostumeName;
    }

    ///<summary>
    ///Finds a customer's full name from their Id or "Unknown" is it is not in the hash table.
    ///</summary>
    private string FindCustomerName(string customerId)
    {
        Customer? customer = _customerTable.Search(customerId);
        if (customer == null)
            return "Unknown";
        return customer.FullName;
    }
}

///<summary>
///TheJSON body sent by the hire form
///</summary>
public class HireRequest
{
    ///<summary>The costume's ID </summary>
    public string? CostumeId { get; set; }
    ///<summary>The customer hiring it (Id)</summary>
    public string? CustomerId { get; set; }
    ///<summary>The hire start date</summary>
    public DateTime? StartDate { get; set; }
    ///<summary>The hire due date</summary>
    public DateTime? DueDate { get; set; }
}
