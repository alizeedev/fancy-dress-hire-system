using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using FancyDressHireSystem.Api.Agent;
using FancyDressHireSystem.Core.Data;
using FancyDressHireSystem.Core.DataStructures;
using FancyDressHireSystem.Core.Models;

namespace FancyDressHireSystem.Api.Controllers;

///<summary>
///API endpoint for the AI costume assistant</summary>
[ApiController]
[Route("/api/chat")]                       
[Authorize]
public class ChatController : ControllerBase
{
    private readonly Kernel _kernel;
    private readonly RentalRepository _rentals;
    private readonly HashTable<Costume> _costumeTable;

    public ChatController(Kernel kernel, RentalRepository rentals, HashTable<Costume> costumeTable)
    {
        _kernel = kernel;
        _rentals = rentals;
        _costumeTable = costumeTable;
    }
    // What the page sends: { "message": "..." }
    public class ChatRequest
    {
        public string Message { get; set; } = "";
    }

    ///<summary>
    ///POST /api/chat, sends the user's message to the AI and returns its reply
    ///</summary>
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { error = "Message is required" });  
        }

        ChatHistory history = new ChatHistory();
        history.AddSystemMessage(
            "You are the Grand Atelier costume hire assistant. Answer briefly and politely. " +
            "Only help with costume hire questions. " +
            "Always use your tools to look up rentals and late fees; never make up data. " +
            "All prices are in Mauritian rupees; write them as Rs, for example Rs 1,200. " +
            "To return a costume use process_return. Never say a costume has been returned; tell the user to click Confirm to finish. " +
            "If a tool returns nothing, tell the user that rental ID was not found. " +
            "Always finish with a complete answer for the user.");
        history.AddUserMessage(request.Message);

        try
        {
            // a copy of the kernel with a fresh ReturnTools, so each message has its own note
            Kernel kernel = _kernel.Clone();
            ReturnTools returnTools = new ReturnTools(_rentals, _costumeTable);    
            kernel.Plugins.AddFromObject(returnTools, "returns");
            IChatCompletionService chat = kernel.GetRequiredService<IChatCompletionService>();
            OpenAIPromptExecutionSettings settings = new OpenAIPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };
            ChatMessageContent answer = await chat.GetChatMessageContentAsync(history, settings, kernel);
            object? confirm = null;
            if (returnTools.ConfirmRentalId != null)                    
            {
                confirm = new { rentalId = returnTools.ConfirmRentalId, lateFee = returnTools.ConfirmLateFee };
            }
            return Ok(new { reply = answer.Content, confirm });  
        }
        catch (Exception ex)
        {
            Console.WriteLine("Chat error: " + ex.Message + " | " + ex.InnerException?.Message);
            Console.WriteLine("Chat error: " + ex);
            return StatusCode(503, new { error = "The assistant can't be reached right now" });
        }
    }
}