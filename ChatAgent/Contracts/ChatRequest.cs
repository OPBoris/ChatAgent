namespace ChatAgent.Contracts;

public class ChatRequest
{
    public string? SessionId { get; set; }
    public required string Message { get; set; }
}
