using ChatAgent.Models;

namespace ChatAgent.Services;

public interface IBarcodeService
{
    /// <summary>Ruft die TEC-IT Barcode API auf und liefert das erzeugte Barcode-Bild zurück.</summary>
    Task<BarcodeImage> GenerateBarcodeAsync(BeverageLabel label, CancellationToken cancellationToken = default);
}
