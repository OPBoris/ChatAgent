namespace ChatAgent.Models;

/// <summary>Der Zustand einer einzelnen Chat-Session: Verlauf + aktueller Etikett-Stand.</summary>
public class ChatSession
{
    public required string SessionId { get; set; }
    public List<ChatMessage> Messages { get; set; } = new();
    public BeverageLabel Label { get; set; } = new();
    public List<string> MissingFields { get; set; } = new();
    public List<string> Issues { get; set; } = new();
    public bool IsComplete { get; set; }
    public BarcodeImage? BarcodeImage { get; set; }
}
