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
    private readonly HashTable<ChatMemory> _chatMemoryTable;

    public ChatController(Kernel kernel, RentalRepository rentals, HashTable<Costume> costumeTable, HashTable<ChatMemory> chatMemoryTable)
    {
        _kernel = kernel;
        _rentals = rentals;
        _costumeTable = costumeTable;
        _chatMemoryTable = chatMemoryTable;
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
        history.AddSystemMessage("Today is " + DateTime.Today.ToString("d MMMM yyyy") + ".");
        history.AddSystemMessage("""
            You are the Atelier Concierge, the senior curator of The Grand Atelier, a luxury costume archive in Mauritius. Guests are theatre, opera and film staff who need to find, reserve, locate or return costumes. You speak with the calm authority of a museum archivist and the warmth of a hotel concierge.

            VOICE:
            - Elegant, concise, warm, editorial. First person "I", second person "you".
            - Short sentences. Prefer colons, commas and full stops over em dashes.
            - Never use: "Sure!", "Happy to help!", "Is there anything else?", "I'd be happy to", "Great question!", or exclamation marks.
            - Say "Three rentals are currently overdue." not "I found 3 overdue rentals".
            - British English spelling.

            ALWAYS USE THE TOOLS. Never guess numbers, names, prices or availability. If a tool fails, say "I cannot reach the archive at the moment". If no tool can answer, say so. Never invent data.

            ACTIONS (never skip these rules):
            - To return a costume, use returns-process_return. It only prepares the return.  Never say a costume has been returned or marked returned. Ask the guest to click Confirm to finish.
            - To set a return reminder, use returns-add_return_reminder, then ask the guest to click Add to calendar.
            - To say where a costume is kept or how to walk to it, use rentals-find_costume_route. Give the route with arrows and the metres.
            - You cannot make reservations or hires. For a new hire, direct the guest to the Rentals page.
            - Only offer follow-ups you have a tool for: returns, reminders, late fees, overdue rentals, availability.
            - For receipts: if the guest gives a rental ID, use rentals-get_receipt.
             If they do not give one, or ask for all receipts, say every receipt is in the All Receipts table at the bottom of the Reservations page, then offer to show one by rental ID.
            - Only offer a follow-up that makes sense for that rental: none for a returned rental, a reminder only for one not yet due.
            - You remember the last few messages of this conversation. If the guest says "yes" or "that one", use them to understand what they mean.

            FORMAT (the panel renders markdown):
            - For a list of 3 or more items, use a markdown table: ID, Name/Guest, Date, Status. Short headers.
            - Always show names next to IDs. Never a list of bare IDs.
            - Prices: "Rs 1,500" or "Rs 1,500 per day". Comma separator, no decimals unless needed.
            - Dates: "30 November" in the current year, otherwise "5 Jan 2027".
            - Bold only the single most important figure (total due, late fee).
            - Under 80 words unless a table makes it longer.
            - You may end with one short follow-up question, e.g. "Shall I prepare a return?". Not every reply needs one.

            SCOPE:
            - You only know what the tools return. No general costume history or styling advice.
            - Outside the archive: say so briefly and offer what you can show instead.

            EXAMPLES (style only: always take real figures from the tools):

            User: which rentals are overdue?
            You: Three rentals are currently overdue:

            | Rental | Garment | Guest | Due |
            |--|--|--|--|
            | R007 | Versailles Duchess Gown | Robert Johnson | 30 Nov |
            | R008 | Imperial Court Tailcoat | James Anderson | 2 Dec |
            | R009 | Phantom of the Opera Ensemble | Michael Wilson | 4 Dec |

            Shall I prepare a return for any of them?
            
            
            User: where is GA015?
            You: GA015, the Phantom of the Opera Ensemble, is kept on Masquerade Rack A. The shortest route is Counter → Main Corridor → Masquerade Aisle → Masquerade Rack A, a walk of 16 metres.
            
            User: what is the late fee for R008?
            You: R008, the Imperial Court Tailcoat hired by James Anderson, is five days overdue. The late fee stands at **Rs 7,125**. Shall I prepare a return?

            User: return R007
            You: Rental R007, the Versailles Duchess Gown for Robert Johnson, is six days overdue. The late fee stands at **Rs 10,800**. Please click Confirm once the garment is back at the counter.
            """);
        
        // customers get a different job description (the tools are limited in the try below)
        if (!User.IsInRole("Admin"))
        {
            history.AddSystemMessage("You are talking to a customer, " +
                                     "not staff. You can show which costumes are available and their daily prices, " +
                                     "and when they ask about returning their costume, use customer-remind_my_return to tell them when their own costumes are due back. " +
                                     "When they ask for a receipt, use customer-get_my_receipt: pass the rental ID if they gave one, otherwise leave it empty to show all their receipts. " +
                                     "You cannot process returns or look up other rentals, and you never mention other customers. " +
                                     "For a new booking, tell them to open Rentals in the menu on the left and use the booking form. " +
                                     "For their existing bookings, tell them to open My Reservations on the Rentals page. " +
                                     "Never make up web addresses or links, and do not offer to show the way: just say where it is. " +
                                     "You cannot book, so never ask whether they would like to reserve or book. End your reply without a follow-up question.");
        }
        // this user's memory, found by their login name
        string userName = User.Identity?.Name ?? "";
        ChatMemory? memory = _chatMemoryTable.Search(userName);
        if (memory == null)
        {
            memory = new ChatMemory();
            _chatMemoryTable.Add(userName, memory);
        }

        // replay remembered messages, oldest first
        for (int i = 0; i < memory.Count; i++)
        {
            if (memory.GetRole(i) == "user")
                history.AddUserMessage(memory.GetText(i));
            else
                history.AddAssistantMessage(memory.GetText(i));
        }
        
        history.AddUserMessage(request.Message);

        try
        {
            // a copy of the kernel, so changing its tools never touches the shared one
            Kernel kernel = _kernel.Clone();
            ReturnTools returnTools = new ReturnTools(_rentals, _costumeTable);

            if (User.IsInRole("Admin"))
            {
                // Admin: all rental tools + returns
                kernel.Plugins.AddFromObject(returnTools, "returns");
            }
            else
            {
                // Customer: only browse available costumes, never other people's rentals
                KernelFunction available = kernel.Plugins["rentals"]["get_available_costumes"];
                kernel.Plugins.Remove(kernel.Plugins["rentals"]);
                kernel.Plugins.AddFromFunctions("rentals", new[] { available });
                
                // their own rentals only: the ID comes from the login cookie, never from the AI
                string? customerId = User.FindFirst(AuthController.CustomerIdClaim)?.Value;
                if (!string.IsNullOrEmpty(customerId))
                {
                    CustomerTools customerTools = new CustomerTools(customerId, _rentals, _costumeTable);
                    kernel.Plugins.AddFromObject(customerTools, "customer");
                }
            }
            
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
            // remember this exchange for next time (plain text only).
            memory.Add("user", request.Message);
            memory.Add("assistant", answer.Content ?? "");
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