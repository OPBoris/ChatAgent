using System.Text.Json.Nodes;

namespace ChatAgent.Services;

/// <summary>Baut das Gemini "responseSchema" (structured output), das exakt auf BeverageLabel abbildet.</summary>
public static class GeminiResponseSchema
{
    public static JsonObject Build()
    {
        var allgemeineDaten = new JsonObject
        {
            ["type"] = "OBJECT",
            ["properties"] = new JsonObject
            {
                ["kategorie"] = StringField(),
                ["volumen"] = StringField(),
                ["gtin"] = StringField()
            }
        };

        var label = new JsonObject
        {
            ["type"] = "OBJECT",
            ["properties"] = new JsonObject
            {
                ["name"] = StringField(),
                ["allgemeineDaten"] = allgemeineDaten,
                ["barcodeTyp"] = new JsonObject
                {
                    ["type"] = "STRING",
                    ["nullable"] = true,
                    ["enum"] = new JsonArray("Ean13", "Ean8", "Code128", "Qr")
                }
            }
        };

        return new JsonObject
        {
            ["type"] = "OBJECT",
            ["properties"] = new JsonObject
            {
                ["assistantMessage"] = new JsonObject { ["type"] = "STRING" },
                ["label"] = label,
                ["missingFields"] = StringArrayField(),
                ["issues"] = StringArrayField(),
                ["isComplete"] = BooleanField()
            },
            ["required"] = new JsonArray("assistantMessage", "label", "missingFields", "issues", "isComplete")
        };
    }

    private static JsonObject StringField() => new() { ["type"] = "STRING", ["nullable"] = true };

    private static JsonObject BooleanField() => new() { ["type"] = "BOOLEAN", ["nullable"] = true };

    private static JsonObject StringArrayField() => new()
    {
        ["type"] = "ARRAY",
        ["nullable"] = true,
        ["items"] = new JsonObject { ["type"] = "STRING" }
    };
}
