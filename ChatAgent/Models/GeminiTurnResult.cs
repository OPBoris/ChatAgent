namespace ChatAgent.Models;

/// <summary>Strukturiertes Ergebnis eines Gemini-Gesprächsschritts.</summary>
public class GeminiTurnResult
{
    /// <summary>Höfliche Nachricht/Rückfrage an den Kunden.</summary>
    public required string AssistantMessage { get; set; }

    /// <summary>Vollständiger, gemergter Stand des Etiketts nach diesem Schritt.</summary>
    public required BeverageLabel Label { get; set; }

    /// <summary>Menschenlesbare Liste noch fehlender Pflichtfelder.</summary>
    public List<string> MissingFields { get; set; } = new();

    /// <summary>Erkannte inkorrekte oder widersprüchliche Angaben.</summary>
    public List<string> Issues { get; set; } = new();

    /// <summary>True, wenn alle Pflichtfelder vollständig und widerspruchsfrei sind.</summary>
    public bool IsComplete { get; set; }
}
