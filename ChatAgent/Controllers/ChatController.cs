using ChatAgent.Contracts;
using ChatAgent.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatAgent.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatOrchestrator _orchestrator;

    public ChatController(IChatOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> SendMessage(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        var session = await _orchestrator.HandleTurnAsync(request.SessionId, request.Message, cancellationToken);

        var lastAssistantMessage = session.Messages.LastOrDefault(m => m.Role == "model");

        var response = new ChatResponse
        {
            SessionId = session.SessionId,
            AssistantMessage = lastAssistantMessage?.Content ?? string.Empty,
            Label = session.Label,
            MissingFields = session.MissingFields,
            Issues = session.Issues,
            IsComplete = session.IsComplete,
            BarcodeImage = lastAssistantMessage?.BarcodeImage
        };

        return Ok(response);
    }
}
