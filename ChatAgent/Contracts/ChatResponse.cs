using ChatAgent.Models;

namespace ChatAgent.Contracts;

public class ChatResponse
{
    public required string SessionId { get; set; }
    public required string AssistantMessage { get; set; }
    public required BeverageLabel Label { get; set; }
    public List<string> MissingFields { get; set; } = new();
    public List<string> Issues { get; set; } = new();
    public bool IsComplete { get; set; }
    public BarcodeImage? BarcodeImage { get; set; }
}
