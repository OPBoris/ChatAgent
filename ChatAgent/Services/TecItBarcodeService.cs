using ChatAgent.Models;
using ChatAgent.Options;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace ChatAgent.Services;

public class TecItBarcodeService : IBarcodeService
{
    private readonly HttpClient _httpClient;
    private readonly TecItOptions _options;

    public TecItBarcodeService(HttpClient httpClient, IOptions<TecItOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<BarcodeImage> GenerateBarcodeAsync(BeverageLabel label, CancellationToken cancellationToken = default)
    {
        var data = label.AllgemeineDaten.Gtin;
        if (string.IsNullOrWhiteSpace(data))
        {
            throw new InvalidOperationException("Kein GTIN im Etikett vorhanden, Barcode kann nicht erstellt werden.");
        }

        if (label.BarcodeTyp is null)
        {
            throw new InvalidOperationException("Kein Barcode-Typ im Etikett festgelegt.");
        }

        var query = new Dictionary<string, string?>
        {
            ["code"] = ToTecItCode(label.BarcodeTyp.Value),
            ["data"] = data,
            ["imagetype"] = _options.ImageType,
            ["translate-esc"] = "on"
        };

        if (!string.IsNullOrWhiteSpace(_options.AccessId))
        {
            query["accessid"] = _options.AccessId;
        }

        var url = QueryHelpers.AddQueryString(_options.BaseUrl, query);

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        var contentType = response.Content.Headers.ContentType?.MediaType ?? $"image/{_options.ImageType}";

        return new BarcodeImage
        {
            ContentType = contentType,
            Base64Data = Convert.ToBase64String(bytes)
        };
    }

    private static string ToTecItCode(BarcodeType type) => type switch
    {
        BarcodeType.Ean13 => "EAN13",
        BarcodeType.Ean8 => "EAN8",
        BarcodeType.Code128 => "Code128",
        BarcodeType.Qr => "QRCode",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };
}
