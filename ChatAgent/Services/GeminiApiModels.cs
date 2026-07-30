namespace ChatAgent.Services;

/// <summary>Rohes Antwort-Envelope der Gemini generateContent API.</summary>
internal class GeminiGenerateContentResponse
{
    public List<GeminiCandidate>? Candidates { get; set; }
}

internal class GeminiCandidate
{
    public GeminiContent? Content { get; set; }
}

internal class GeminiContent
{
    public List<GeminiPart>? Parts { get; set; }
}

internal class GeminiPart
{
    public string? Text { get; set; }
}
