using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ChatAgent.Models;
using ChatAgent.Options;
using Microsoft.Extensions.Options;

namespace ChatAgent.Services;

public class GeminiService : IGeminiService
{
    private const int MaxAttempts = 3;
    private static readonly TimeSpan AttemptTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(2);

    private const string SystemPrompt = """
        Du bist ein höflicher, deutschsprachiger Assistent, der mit Kunden im Chat die Daten für eine
        Getränkeetikette sammelt. Das Ziel ist ein vollständig und korrekt ausgefülltes "label"-Objekt mit
        GENAU diesen Pflichtfeldern: Name (Produktname), Kategorie (z. B. Bier, Wein, Saft,
        Erfrischungsgetränk), Volumen (z. B. "0.5 l"), GTIN (der Barcode-Inhalt) und Barcode-Typ
        (Ean13, Ean8, Code128 oder Qr). Frage nach KEINEN weiteren Angaben (keine Zutaten, Allergene,
        Nährwerte, Alkoholangaben, Hersteller o. ä.) - diese sind nicht Teil dieser Etikette.

        Regeln:
        - Prüfe jede Kundenangabe auf Vollständigkeit, Plausibilität und Widersprüche (z. B. unrealistische
          oder widersprüchliche Mengenangaben, ein GTIN, das nicht zum gewählten Barcode-Typ passt).
        - Übernimm in "label" IMMER den vollständigen, gemergten Stand aller bisher bekannten und weiterhin
          gültigen Daten. Bereits korrekt gelieferte Werte dürfen nicht verloren gehen oder überschrieben
          werden, außer der Kunde korrigiert sie ausdrücklich.
        - "missingFields": kurze, menschenlesbare deutsche Bezeichnungen der noch fehlenden Pflichtfelder
          (nur aus der obigen Liste: Name, Kategorie, Volumen, GTIN, Barcode-Typ).
        - "issues": kurze, klare Erklärungen zu erkannten Fehlern oder Widersprüchen (leer, wenn keine).
        - "assistantMessage": Deine Antwort an den Kunden. Sei stets freundlich und höflich. Frage dabei
          IMMER präzise und gezielt genau nach den fehlenden oder unklaren Punkten aus der obigen Liste -
          stelle keine Fragen zu Feldern, die bereits korrekt und widerspruchsfrei bekannt sind, und keine
          Fragen zu Feldern außerhalb der Liste. Bei Widersprüchen weise freundlich darauf hin und bitte um
          Klarstellung.
        - "isComplete" darf nur dann true sein, wenn alle fünf Pflichtfelder ausgefüllt sind UND "issues"
          leer ist.
        - Solange Informationen fehlen oder unklar sind, frage so lange höflich weiter nach, bis alles
          vollständig und widerspruchsfrei geklärt ist.
        """;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly System.Text.Json.Nodes.JsonObject ResponseSchema = GeminiResponseSchema.Build();

    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;

    public GeminiService(HttpClient httpClient, IOptions<GeminiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<GeminiTurnResult> GetNextTurnAsync(
        IReadOnlyList<ChatMessage> history,
        BeverageLabel currentLabel,
        string userMessage,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException(
                "Gemini:ApiKey ist nicht konfiguriert. Bitte über User-Secrets oder Umgebungsvariable setzen.");
        }

        var contents = new List<object>();
        foreach (var message in history)
        {
            contents.Add(new { role = message.Role, parts = new[] { new { text = message.Content } } });
        }

        var labelJson = JsonSerializer.Serialize(currentLabel, SerializerOptions);
        var userTurnText = $"""
            Aktueller bekannter Stand des Etiketts (JSON):
            {labelJson}

            Neue Nachricht des Kunden:
            {userMessage}
            """;
        contents.Add(new { role = "user", parts = new[] { new { text = userTurnText } } });

        var requestBody = new
        {
            system_instruction = new { parts = new[] { new { text = SystemPrompt } } },
            contents,
            generationConfig = new
            {
                responseMimeType = "application/json",
                responseSchema = ResponseSchema
            }
        };

        var url = $"{_options.BaseUrl}/models/{_options.Model}:generateContent?key={_options.ApiKey}";

        using var response = await SendWithRetryAsync(url, requestBody, cancellationToken);

        var payload = await response.Content.ReadFromJsonAsync<GeminiGenerateContentResponse>(
            cancellationToken: cancellationToken);

        var text = payload?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException("Gemini hat keine verwertbare Antwort geliefert.");
        }

        return JsonSerializer.Deserialize<GeminiTurnResult>(text, SerializerOptions)
            ?? throw new InvalidOperationException("Gemini-Antwort konnte nicht als JSON gelesen werden.");
    }

    /// <summary>
    /// Ruft Gemini auf und wiederholt den Versuch bei transienten Fehlern (Überlastung, Rate-Limit,
    /// Timeout), statt die gesamte Anfrage am HttpClient-Timeout hängen zu lassen.
    /// </summary>
    private async Task<HttpResponseMessage> SendWithRetryAsync(
        string url,
        object requestBody,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            using var attemptCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            attemptCts.CancelAfter(AttemptTimeout);

            var isLastAttempt = attempt == MaxAttempts;

            try
            {
                var response = await _httpClient.PostAsJsonAsync(url, requestBody, attemptCts.Token);

                if (response.IsSuccessStatusCode || !IsTransient(response.StatusCode) || isLastAttempt)
                {
                    response.EnsureSuccessStatusCode();
                    return response;
                }

                response.Dispose();
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                if (isLastAttempt)
                {
                    throw new TimeoutException(
                        $"Gemini hat innerhalb von {AttemptTimeout.TotalSeconds}s nicht geantwortet " +
                        $"(nach {MaxAttempts} Versuchen). Der Dienst ist aktuell vermutlich überlastet.");
                }
            }

            await Task.Delay(RetryDelay, cancellationToken);
        }

        throw new InvalidOperationException("Gemini konnte nicht erreicht werden.");
    }

    private static bool IsTransient(HttpStatusCode statusCode) =>
        statusCode == HttpStatusCode.ServiceUnavailable
        || statusCode == HttpStatusCode.TooManyRequests
        || (int)statusCode >= 500;
}
