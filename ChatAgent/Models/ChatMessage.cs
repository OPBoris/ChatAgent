namespace ChatAgent.Models;

/// <summary>Eine Nachricht im bisherigen Gesprächsverlauf.</summary>
public class ChatMessage
{
    /// <summary>"user" oder "model" (Gemini-Rollenbezeichnung).</summary>
    public required string Role { get; set; }

    public required string Content { get; set; }

    /// <summary>Gesetzt, wenn diese Nachricht den fertigen Barcode enthält.</summary>
    public BarcodeImage? BarcodeImage { get; set; }
}
