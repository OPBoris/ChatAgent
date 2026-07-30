using ChatAgent.Models;

namespace ChatAgent.Services;

public interface IGeminiService
{
    /// <summary>
    /// Führt einen Gesprächsschritt aus: sendet Verlauf, bisherigen Etikett-Stand und neue Kundennachricht
    /// an Gemini und erhält eine strukturierte Antwort (Rückfrage, gemergtes Etikett, fehlende Felder, Widersprüche).
    /// </summary>
    Task<GeminiTurnResult> GetNextTurnAsync(
        IReadOnlyList<ChatMessage> history,
        BeverageLabel currentLabel,
        string userMessage,
        CancellationToken cancellationToken = default);
}
