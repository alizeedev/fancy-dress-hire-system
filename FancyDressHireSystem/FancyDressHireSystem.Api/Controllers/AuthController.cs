using FancyDressHireSystem.Api.Models;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Models;
using FancyDressHireSystem.Core.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FancyDressHireSystem.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    
    private readonly UserRepository _users;
    private readonly HashTable<Customer> _customerTable;

    ///<summary>Name of the cookie claim that holds the logged in customer's ID</summary>
    public const string CustomerIdClaim = "CustomerId";

    public AuthController(UserRepository users, HashTable<Customer> customerTable)
    {
        _users = users;
        _customerTable = customerTable;
    }
    
    // Checks the username and password against the database
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { error = "Please provide a username and password" });
        }
        
        User? user;
        try
        {
            user = await _users.GetByUsernameAsync(request.UserName);
        }
        catch (InvalidOperationException)                                  
        {
            return StatusCode(500, new { error = "Database is not available" });   
        }
        if (user == null)
        {
            return Unauthorized(new { error = "Invalid username or password" });
        }

        if (!PasswordHasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            return Unauthorized(new { error = "Invalid username or password" });
        }


        //Admins have no CustomerId, customers get it stored in their login cookie
        Claim[] claims = user.CustomerId == null
            ? new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.UserRole)
            }
            : new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.UserRole),
                new Claim(CustomerIdClaim, user.CustomerId)

            };

        
        ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        ClaimsPrincipal principal = new ClaimsPrincipal(identity);
        
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        string? fullName = user.CustomerId == null ? null : _customerTable.Search(user.CustomerId)?.FullName;
        return Ok(new { userName = user.UserName, userRole = user.UserRole, customerId = user.CustomerId, fullName });
    }

    ///<summary>
    ///POST /api/auth/register, a new customer creates their account and login</summary>
    ///<returns>201 with the username and customer ID, 400 for bad details or taken user or 500 if database is down</returns>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        ///Check the login details (the customer class checks name, email and phone)
        string userName = (request.Username ?? "").Trim();
        if (userName.Length < 3 || userName.Length > 20)
            return BadRequest(new { error = "Username must be between 3 to 20 characters" });
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 8)
            return BadRequest(new { error = "Password must be at least 8 characters long" });

        //Hash the password: only hash and salt are saved
        string salt= PasswordHasher.GenerateSalt();
        string hash = PasswordHasher.Hash(request.Password, salt);
        try
        {
            //save the customer and their login together
            Customer customer = await _users.RegisterCustomerAsync(
               request.FullName ?? "", request.Email ?? "", request.Phone ?? "", userName, hash, salt);
            //Keep the ucstomer's HashTable in step with database
            if (_customerTable.Search(customer.CustomerId) == null)
                _customerTable.Add(customer.CustomerId, customer);
            return StatusCode(201, new { userName, customerId = customer.CustomerId });
        }

        catch (ArgumentException ex)
        {
            //Bad name/email/phone or the username is already taken
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(500, new { error = "Database is not available" });
        }
    }
    
    // Logs the user out by deleting their login cookie
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok();
    }
    
    // Returns the user who is currently logged in
    [Authorize]
    [HttpGet("me")]
    public IActionResult CurrentUser()
    {
        string? username = User.Identity?.Name;
        string? role = User.FindFirst(ClaimTypes.Role)?.Value;
        string? customerId = User.FindFirst(CustomerIdClaim)?.Value;
        string? fullName = customerId == null ? null : _customerTable.Search(customerId)?.FullName;

        return Ok(new { userName = username, userRole = role, customerId, fullName });
    }
}
