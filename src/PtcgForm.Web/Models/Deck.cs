namespace PtcgForm.Web.Models;

public sealed class Deck
{
    public List<DeckEntry> Pokemon { get; } = new();
    public List<DeckEntry> Trainers { get; } = new();
    public List<DeckEntry> Energy { get; } = new();

    public int TotalCards =>
        Pokemon.Sum(e => e.Quantity) +
        Trainers.Sum(e => e.Quantity) +
        Energy.Sum(e => e.Quantity);
}
