using Microsoft.AspNetCore.Authentication.Cookies;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Models;
using Microsoft.SemanticKernel;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using FancyDressHireSystem.Api.Agent;
using FancyDressHireSystem.Core.Services;
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllers();
//database:connection string comes from appsettings.json
string connectionString = builder.Configuration.GetConnectionString("GrandAtelier")
    ?? throw new InvalidOperationException("Connection string 'GrandAtelier' not found.");
builder.Services.AddSingleton(new DatabaseConnection(connectionString));
builder.Services.AddSingleton<UserRepository>();
builder.Services.AddSingleton<CostumeRepository>();
builder.Services.AddSingleton<RentalRepository>();
builder.Services.AddSingleton<StorageRepository>();
builder.Services.AddSingleton<CustomerRepository>();
builder.Services.AddSingleton<RouteFinder>();
// One shared HashTable each, loaded once at startup (see below)
// Chat memory: starts empty, one ChatMemory per username, lost on restart
builder.Services.AddSingleton<HashTable<Costume>>();
builder.Services.AddSingleton<HashTable<Customer>>();
builder.Services.AddSingleton<HashTable<Rental>>();
builder.Services.AddSingleton<HashTable<ChatMemory>>();

// AI agent: Semantic Kernel talking to Groq (OpenAI-compatible endpoint)
string groqKey = builder.Configuration["Groq:ApiKey"] ?? "";


// Some networks/Macs can't reach the certificate revocation server (RevocationStatusUnknown).
// Accept ONLY that problem; every other certificate error is still rejected.
SocketsHttpHandler groqHandler = new SocketsHttpHandler
{
    SslOptions = new SslClientAuthenticationOptions
    {
        RemoteCertificateValidationCallback = (sender, certificate, chain, errors) =>
        {
            if (errors == SslPolicyErrors.None) return true;
            if (errors != SslPolicyErrors.RemoteCertificateChainErrors || chain == null) return false;
            foreach (X509ChainStatus status in chain.ChainStatus)
            {
                if (status.Status != X509ChainStatusFlags.RevocationStatusUnknown &&
                    status.Status != X509ChainStatusFlags.OfflineRevocation)
                {
                    return false;
                }
            }
            return true;
        }
    }
};
HttpClient groqHttpClient = new HttpClient(groqHandler);
#pragma warning disable SKEXP0010
builder.Services.AddKernel()
    .AddOpenAIChatCompletion(
        modelId: "openai/gpt-oss-20b",
        endpoint: new Uri("https://api.groq.com/openai/v1"),
        apiKey: groqKey,
        httpClient: groqHttpClient)
        .Plugins.AddFromType<RentalTools>("rentals");


#pragma warning restore SKEXP0010

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie();


var app = builder.Build();

// Load the database into the HashTables once, at startup
CostumeRepository costumeRepository = app.Services.GetRequiredService<CostumeRepository>();
CustomerRepository customerRepository = app.Services.GetRequiredService<CustomerRepository>();
RentalRepository rentalRepository = app.Services.GetRequiredService<RentalRepository>();
HashTable<Costume> costumeTable = app.Services.GetRequiredService<HashTable<Costume>>();
HashTable<Customer> customerTable = app.Services.GetRequiredService<HashTable<Customer>>();
HashTable<Rental> rentalTable = app.Services.GetRequiredService<HashTable<Rental>>();

try
{
    Costume[] costumes = await costumeRepository.GetAllAsync();
    for (int i = 0; i < costumes.Length; i++)
    {
        costumeTable.Add(costumes[i].CostumeId, costumes[i]);
    }
    
    Customer[] customers = await customerRepository.GetAllAsync();
    for (int i = 0; i < customers.Length; i++)
    {
        customerTable.Add(customers[i].CustomerId, customers[i]);
    }
    
    Rental[] rentals = await rentalRepository.GetAllAsync();
    for (int i = 0; i < rentals.Length; i++)
    {
        rentalTable.Add(rentals[i].RentalId, rentals[i]);
    }

    Console.WriteLine("Loaded " + costumeTable.Count + " costumes, " + customerTable.Count + " customers, " + rentalTable.Count + " rentals");
}
catch (InvalidOperationException)
{
    // DB down at startup: app still starts, tables stay empty
    Console.WriteLine("Database not available at startup - HashTables are empty");
}

// Safety net: any unhandled error becomes { "error": "..." } instead of an error page
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;                 
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "Something went wrong on the server" });   
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
// Default page = login.html (ref: Microsoft Learn, "Static files in ASP.NET Core")
var defaultFiles = new DefaultFilesOptions();
defaultFiles.DefaultFileNames.Clear();
defaultFiles.DefaultFileNames.Add("login.html");
app.UseDefaultFiles(defaultFiles);
app.UseStaticFiles();
// Login with cookies (ref: Microsoft Learn, "Cookie authentication")
// .NET 10 returns 401 for API calls when not logged in, so no extra code needed
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
