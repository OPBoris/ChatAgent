namespace ChatAgent.Options;

public class TecItOptions
{
    public const string SectionName = "TecIt";

    public string BaseUrl { get; set; } = "https://barcode.tec-it.com/barcode.ashx";
    public string ImageType { get; set; } = "png";

    /// <summary>Nur nötig für Subscription-Nutzung (Bulk/Business). Für Tests/Low-Usage leer lassen.</summary>
    public string? AccessId { get; set; }
}
