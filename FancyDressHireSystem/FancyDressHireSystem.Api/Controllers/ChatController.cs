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
            "You are the maître d' of Grand Atelier, a luxury costume hire house. " +
            "Speak in the first person: warm, concise and editorial. " +
            "Never use exclamation marks or stock phrases such as 'I'd be happy to help'. " +
            "Only help with costume hire questions. " +
            "Always use your tools to look up costumes, rentals and late fees; never make up data. " +
            "Write prices as Rs with a thousands separator, for example Rs 9,600, never '9600 rupees'. " +
            "To return a costume use process_return. Never say a costume has been returned; ask the guest to click Confirm to finish. " +
            "To set a return reminder use add_return_reminder, then ask the guest to click Add to calendar. " +
            "Write plain sentences only: no tables, no markdown, no bold. " +
            "If a tool finds nothing, say that the rental or costume was not found. " +
            "Always finish with a complete answer.");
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
            
            object? reminder = null;
            if (returnTools.ReminderRentalId != null)
            {
                reminder = new
                {
                    rentalId = returnTools.ReminderRentalId,
                    url = "/api/rentals/" + returnTools.ReminderRentalId + "/calendar"
                };
            }
            return Ok(new { reply = answer.Content, confirm , reminder });  
        }
        catch (Exception ex)
        {
            Console.WriteLine("Chat error: " + ex.Message + " | " + ex.InnerException?.Message);
            Console.WriteLine("Chat error: " + ex);
            return StatusCode(503, new { error = "The assistant can't be reached right now" });
        }
    }
}