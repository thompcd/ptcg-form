namespace PtcgForm.Web.Models;

public enum DeckFormat { None, Standard, Expanded }

public sealed class DeckMetadata
{
    public string? PlayerName { get; set; }
    public string? PlayerId { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DeckFormat Format { get; set; } = DeckFormat.None;
}
