using ChatAgent.Models;

namespace ChatAgent.Services;

public class ChatOrchestrator : IChatOrchestrator
{
    private readonly IChatSessionStore _sessionStore;
    private readonly IGeminiService _geminiService;
    private readonly IBarcodeService _barcodeService;

    public ChatOrchestrator(IChatSessionStore sessionStore, IGeminiService geminiService, IBarcodeService barcodeService)
    {
        _sessionStore = sessionStore;
        _geminiService = geminiService;
        _barcodeService = barcodeService;
    }

    public async Task<ChatSession> HandleTurnAsync(
        string? sessionId,
        string userMessage,
        CancellationToken cancellationToken = default)
    {
        var session = _sessionStore.GetOrCreate(sessionId);

        var result = await _geminiService.GetNextTurnAsync(
            session.Messages,
            session.Label,
            userMessage,
            cancellationToken);

        session.Messages.Add(new ChatMessage { Role = "user", Content = userMessage });

        var assistantMessage = new ChatMessage { Role = "model", Content = result.AssistantMessage };

        // Nicht blind überschreiben: Gemini liefert bei jedem Turn ein eigenständiges "label" und
        // wiederholt dabei nicht immer zuverlässig bereits bekannte Felder aus früheren Turns. Daher
        // Feld für Feld mergen und nur überschreiben, wenn tatsächlich ein neuer Wert geliefert wurde.
        session.Label = MergeLabel(session.Label, result.Label);
        session.MissingFields = result.MissingFields;
        session.Issues = result.Issues;
        session.IsComplete = result.IsComplete && IsLabelActuallyComplete(session.Label);

        if (session.IsComplete && session.BarcodeImage is null)
        {
            var barcode = await _barcodeService.GenerateBarcodeAsync(session.Label, cancellationToken);
            session.BarcodeImage = barcode;
            assistantMessage.BarcodeImage = barcode;
        }

        session.Messages.Add(assistantMessage);

        return session;
    }

    private static BeverageLabel MergeLabel(BeverageLabel previous, BeverageLabel incoming) => new()
    {
        Name = Coalesce(incoming.Name, previous.Name),
        BarcodeTyp = incoming.BarcodeTyp ?? previous.BarcodeTyp,
        AllgemeineDaten = new GeneralData
        {
            Kategorie = Coalesce(incoming.AllgemeineDaten.Kategorie, previous.AllgemeineDaten.Kategorie),
            Volumen = Coalesce(incoming.AllgemeineDaten.Volumen, previous.AllgemeineDaten.Volumen),
            Gtin = Coalesce(incoming.AllgemeineDaten.Gtin, previous.AllgemeineDaten.Gtin)
        }
    };

    private static string? Coalesce(string? incoming, string? previous) =>
        string.IsNullOrWhiteSpace(incoming) ? previous : incoming;

    /// <summary>
    /// Prüft die Pflichtfelder unabhängig von Geminis "isComplete"-Einschätzung, damit ein
    /// fälschlich gesetztes isComplete nicht zu einem Absturz beim Barcode-Aufruf führt.
    /// </summary>
    private static bool IsLabelActuallyComplete(BeverageLabel label) =>
        !string.IsNullOrWhiteSpace(label.Name)
        && !string.IsNullOrWhiteSpace(label.AllgemeineDaten.Kategorie)
        && !string.IsNullOrWhiteSpace(label.AllgemeineDaten.Volumen)
        && !string.IsNullOrWhiteSpace(label.AllgemeineDaten.Gtin)
        && label.BarcodeTyp is not null;
}
