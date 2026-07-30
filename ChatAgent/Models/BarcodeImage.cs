namespace ChatAgent.Models;

/// <summary>Das von TEC-IT erzeugte Barcode-Bild.</summary>
public class BarcodeImage
{
    public required string ContentType { get; set; }
    public required string Base64Data { get; set; }
}
