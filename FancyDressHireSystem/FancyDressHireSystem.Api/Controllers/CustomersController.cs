using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Api.Controllers;

///<summary>
///API endpoints for customers</summary>
[ApiController]
[Route("/api/customers")]
[Authorize(Roles = "Admin")]  //the whole controller is admin only
public class CustomersController : ControllerBase
{
    private readonly CustomerRepository _customers;
    private readonly HashTable<Customer> _customerTable;
    ///<summary>
    ///Creates the controller with customer repository and HashTable
    ///</summary>
    public CustomersController(CustomerRepository customers, HashTable<Customer> customerTable)
    {
        _customers = customers;
        _customerTable = customerTable;
    }
    ///<summary>
    ///GET/api/customers, every customer for the hire form dropdown
    ///</summary>
    ///<returns>200 with all customers, from the HashTable if the database is down.</returns>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            Customer[] customers = await _customers.GetAllAsync();
            return Ok(customers);
        }
        catch (InvalidOperationException)
        {
            // DB down: serve the copy loaded at startup
            Customer[] backup = _customerTable.GetAll();
            return Ok(backup);
        }
    }
    ///<summary>
    ///POST/api/customers, adds a new customer</summary>
    ///<param name="request">The new customer's ID, name,email and phone.</param>
    ///<returns>201 with the new customer, 400 if the details are invalid or 500 if database is down.</returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request)
    {
        try
        {
            //The customer constructor checks every field(empty name, invalid email or phone)
            Customer customer = new Customer(
                request.CustomerId ?? "",
                request.FullName ?? "",
                request.Email ?? "",
                request.Phone ?? "");
            await _customers.InsertAsync(customer);
            _customerTable.Add(customer.CustomerId, customer);
            return StatusCode(201, customer);        
        }

        catch (ArgumentException ex)
        {
            //Bad details or a customer with that ID already exists
            return BadRequest(new { error = ex.Message });
        }

        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
            

        }

    }  

}

///<summary>
///The JSON body sent by the "Add customer" form</summary>
public class CreateCustomerRequest
{
    ///<summary>The new customer's id</summary>
    public string? CustomerId { get; set; }

    ///<summary>The customer's full name</summary>
    public string? FullName { get; set; }

    ///<summary>The customer's email address</summary>
    public string? Email { get; set; }

    ///<summary>The customer's phone number.</summary>
    public string? Phone { get; set; }
}
