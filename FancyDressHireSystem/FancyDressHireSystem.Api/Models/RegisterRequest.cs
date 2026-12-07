namespace FancyDressHireSystem.Api.Models;

///<summary>
///TheJSON body sent by the register page
///</summary>
public class RegisterRequest 
{
    ///<summary>The customer's full name</summary>
    public string FullName { get; set; } = "";

    ///<summary>The customer's email address</summary>
    public string Email { get; set; } = "";

    ///<summary>The customer's phone number</summary>
    public string Phone { get; set; } = "";

    ///<summary>The login name they choose</summary>
    public string Username { get; set; } = "";

    ///<summary>The password they choose</summary>
    public string Password { get; set; } = "";
}

