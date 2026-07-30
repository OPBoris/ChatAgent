namespace ChatAgent.Models;

/// <summary>Allgemeine Daten des Getränks, die auf dem Etikett angegeben werden müssen.</summary>
public class GeneralData
{
    public string? Kategorie { get; set; }
    public string? Volumen { get; set; }
    public string? Gtin { get; set; }
}
