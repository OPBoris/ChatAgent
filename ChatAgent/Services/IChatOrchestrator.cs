using ChatAgent.Models;

namespace ChatAgent.Services;

public interface IChatOrchestrator
{
    /// <summary>
    /// Verarbeitet eine neue Kundennachricht: ruft Gemini auf, aktualisiert den Session-Zustand
    /// (Verlauf, gemergtes Etikett, fehlende Felder, Widersprüche) und gibt die aktualisierte Session zurück.
    /// </summary>
    Task<ChatSession> HandleTurnAsync(string? sessionId, string userMessage, CancellationToken cancellationToken = default);
}
