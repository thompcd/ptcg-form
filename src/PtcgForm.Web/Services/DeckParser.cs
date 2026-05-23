using System.Text.RegularExpressions;
using PtcgForm.Web.Models;

namespace PtcgForm.Web.Services;

public static class DeckParser
{
    // Matches lines like:
    //   3 Mega Lopunny ex PFL 84
    //   1 Basic {P} Energy Energy 13
    //   2 Pokégear 3.0 SVI 186
    // Capture: qty, name, set, collector#
    private static readonly Regex EntryRegex = new(
        @"^\s*(?<qty>\d+)\s+(?<name>.+?)\s+(?<set>[A-Za-z0-9{}\-]+)\s+(?<num>\d+[a-zA-Z]?)\s*$",
        RegexOptions.Compiled);

    public static Deck Parse(string text)
    {
        var deck = new Deck();
        List<DeckEntry>? current = null;

        foreach (var rawLine in text.Replace("\r\n", "\n").Split('\n'))
        {
            var line = rawLine.Trim();
            if (line.Length == 0) continue;

            // Section header: "Pokémon: 9", "Trainer: 18", "Energy: 4"
            var header = MatchSectionHeader(line);
            if (header is not null)
            {
                current = header switch
                {
                    "pokemon" => deck.Pokemon,
                    "trainer" => deck.Trainers,
                    "energy" => deck.Energy,
                    _ => current,
                };
                continue;
            }

            if (line.StartsWith("Total Cards", StringComparison.OrdinalIgnoreCase)) continue;

            if (current is null) continue;

            var m = EntryRegex.Match(line);
            if (!m.Success) continue;

            var qty = int.Parse(m.Groups["qty"].Value);
            var name = m.Groups["name"].Value.Trim();
            var set = m.Groups["set"].Value.Trim();
            var num = m.Groups["num"].Value.Trim();

            current.Add(new DeckEntry(qty, name, set, num));
        }

        return deck;
    }

    private static string? MatchSectionHeader(string line)
    {
        var lower = line.ToLowerInvariant();
        if (lower.StartsWith("pokémon") || lower.StartsWith("pokemon")) return "pokemon";
        if (lower.StartsWith("trainer")) return "trainer";
        if (lower.StartsWith("energy")) return "energy";
        return null;
    }
}
