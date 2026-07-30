namespace ChatAgent.Models;

/// <summary>Der über den Chat gesammelte Datenstand einer Getränkeetikette.</summary>
public class BeverageLabel
{
    public string? Name { get; set; }
    public GeneralData AllgemeineDaten { get; set; } = new();
    public BarcodeType? BarcodeTyp { get; set; }
}
