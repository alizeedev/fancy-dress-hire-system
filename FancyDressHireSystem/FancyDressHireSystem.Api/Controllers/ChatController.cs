using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace FancyDressHireSystem.Api.Controllers;

///<summary>
///API endpoint for the AI costume assistant</summary>
[ApiController]
[Route("/api/chat")]                       
[Authorize]
public class ChatController : ControllerBase
{
    private readonly Kernel _kernel;

    public ChatController(Kernel kernel)
    {
        _kernel = kernel;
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
            "If a tool returns nothing, tell the user that rental ID was not found.. " +
            "Always finish with a complete answer for the user.");
        history.AddUserMessage(request.Message);

        try
        {
            IChatCompletionService chat = _kernel.GetRequiredService<IChatCompletionService>();
            OpenAIPromptExecutionSettings settings = new OpenAIPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };
            ChatMessageContent answer = await chat.GetChatMessageContentAsync(history, settings, _kernel);
            return Ok(new { reply = answer.Content, confirm = (object?)null });   
        }
        catch (Exception ex)
        {
            Console.WriteLine("Chat error: " + ex.Message + " | " + ex.InnerException?.Message);
            Console.WriteLine("Chat error: " + ex);
            return StatusCode(503, new { error = "The assistant can't be reached right now" });
        }
    }
}