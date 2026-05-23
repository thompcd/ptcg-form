using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PdfSharpCore.Pdf.IO;
using PtcgForm.Web.Models;

namespace PtcgForm.Web.Services;

public sealed class PdfFillerService
{
    // Deck-row column x-coordinates (left edge), in PDF points from top-left.
    private const double ColQty = 270;
    private const double ColName = 302;
    private const double ColSet = 480;
    private const double ColNum = 510;
    // ColReg = 553; reserved — regulation mark is not in the input format.

    private const double NameMaxWidth = 175; // ~302 to 477 for Pokémon (with set/coll cols)
    private const double NameMaxWidthWide = 270; // ~302 to 572 when set/coll cols are unused
    private const double RowOffsetAboveDivider = 3.5;

    private static readonly double[] PokemonRows =
        { 208.5, 221.6, 234.8, 247.4, 260.5, 273.6, 286.7, 300.3, 313.5, 326.6 };

    private static readonly double[] TrainerRows =
        { 384.7, 397.8, 410.9, 423.6, 436.7, 449.8, 462.9, 476.5, 489.6, 502.8, 515.9, 528.5, 541.6, 554.7, 567.8, 581.4, 594.6, 607.7 };

    private static readonly double[] EnergyRows =
        { 666.6, 679.7, 692.8, 706.0 };

    // Header field positions
    private const double HeaderBaselineY = 79;
    private const double PlayerNameX = 87;
    private const double PlayerIdX = 275;
    private const double DobMonthX = 500;
    private const double DobDayX = 521;
    private const double DobYearX = 547;

    // Format checkboxes (center coordinates of each box)
    private const double FormatBoxY = 49.5;
    private const double FormatStandardX = 159.5;
    private const double FormatExpandedX = 209.4;

    public byte[] Fill(byte[] templatePdf, Deck deck, DeckMetadata metadata, out List<string> warnings)
    {
        warnings = new List<string>();

        using var ms = new MemoryStream(templatePdf);
        using var doc = PdfReader.Open(ms, PdfDocumentOpenMode.Modify);
        var page = doc.Pages[0];

        using (var gfx = XGraphics.FromPdfPage(page))
        {
            var bodyFont = new XFont("Roboto", 9, XFontStyle.Regular);
            var headerFont = new XFont("Roboto", 10, XFontStyle.Regular);
            var checkFont = new XFont("Roboto", 11, XFontStyle.Bold);

            DrawHeader(gfx, headerFont, checkFont, metadata);

            DrawSection(gfx, bodyFont, deck.Pokemon, PokemonRows, "Pokémon", warnings, includeSetAndNumber: true);
            DrawSection(gfx, bodyFont, CollapseByName(deck.Trainers), TrainerRows, "Trainer", warnings, includeSetAndNumber: false);
            DrawSection(gfx, bodyFont, CollapseByName(deck.Energy), EnergyRows, "Energy", warnings, includeSetAndNumber: false);
        }

        using var outMs = new MemoryStream();
        doc.Save(outMs, closeStream: false);
        return outMs.ToArray();
    }

    private static void DrawHeader(XGraphics gfx, XFont font, XFont checkFont, DeckMetadata md)
    {
        if (!string.IsNullOrWhiteSpace(md.PlayerName))
            gfx.DrawString(md.PlayerName, font, XBrushes.Black, new XPoint(PlayerNameX, HeaderBaselineY));

        if (!string.IsNullOrWhiteSpace(md.PlayerId))
            gfx.DrawString(md.PlayerId, font, XBrushes.Black, new XPoint(PlayerIdX, HeaderBaselineY));

        if (md.DateOfBirth is { } dob)
        {
            gfx.DrawString(dob.Month.ToString("D2"), font, XBrushes.Black, new XPoint(DobMonthX, HeaderBaselineY));
            gfx.DrawString(dob.Day.ToString("D2"), font, XBrushes.Black, new XPoint(DobDayX, HeaderBaselineY));
            gfx.DrawString(dob.Year.ToString("D4"), font, XBrushes.Black, new XPoint(DobYearX, HeaderBaselineY));
        }

        if (md.Format == DeckFormat.Standard)
            DrawCheckmark(gfx, checkFont, FormatStandardX, FormatBoxY);
        else if (md.Format == DeckFormat.Expanded)
            DrawCheckmark(gfx, checkFont, FormatExpandedX, FormatBoxY);
    }

    private static void DrawCheckmark(XGraphics gfx, XFont font, double centerX, double centerY)
    {
        const string mark = "X";
        var size = gfx.MeasureString(mark, font);
        gfx.DrawString(mark, font, XBrushes.Black,
            new XPoint(centerX - size.Width / 2, centerY + size.Height / 4));
    }

    private static void DrawSection(
        XGraphics gfx,
        XFont body,
        IReadOnlyList<DeckEntry> entries,
        double[] rows,
        string sectionLabel,
        List<string> warnings,
        bool includeSetAndNumber)
    {
        var renderCount = Math.Min(entries.Count, rows.Length);
        if (entries.Count > rows.Length)
        {
            warnings.Add($"{sectionLabel}: {entries.Count} entries but form has only {rows.Length} rows — extra entries omitted.");
        }

        var maxNameWidth = includeSetAndNumber ? NameMaxWidth : NameMaxWidthWide;

        for (var i = 0; i < renderCount; i++)
        {
            var entry = entries[i];
            var y = rows[i] - RowOffsetAboveDivider;

            gfx.DrawString(entry.Quantity.ToString(), body, XBrushes.Black,
                new XPoint(ColQty, y));

            var displayName = TruncateToFit(gfx, body, entry.Name, maxNameWidth);
            gfx.DrawString(displayName, body, XBrushes.Black,
                new XPoint(ColName, y));

            if (includeSetAndNumber)
            {
                gfx.DrawString(entry.SetCode, body, XBrushes.Black,
                    new XPoint(ColSet, y));

                gfx.DrawString(entry.CollectorNumber, body, XBrushes.Black,
                    new XPoint(ColNum, y));
            }
        }
    }

    private static List<DeckEntry> CollapseByName(IReadOnlyList<DeckEntry> entries)
    {
        var indexByName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var result = new List<DeckEntry>();
        foreach (var e in entries)
        {
            if (indexByName.TryGetValue(e.Name, out var idx))
            {
                var existing = result[idx];
                result[idx] = existing with { Quantity = existing.Quantity + e.Quantity };
            }
            else
            {
                indexByName[e.Name] = result.Count;
                result.Add(e);
            }
        }
        return result;
    }

    private static string TruncateToFit(XGraphics gfx, XFont font, string text, double maxWidth)
    {
        if (gfx.MeasureString(text, font).Width <= maxWidth) return text;
        var ellipsis = "…";
        var t = text;
        while (t.Length > 1 && gfx.MeasureString(t + ellipsis, font).Width > maxWidth)
        {
            t = t[..^1];
        }
        return t + ellipsis;
    }
}
