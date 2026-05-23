using System.Net.Http.Json;
using PdfSharpCore.Fonts;
using PtcgForm.Web.Models;

namespace PtcgForm.Web.Services;

public sealed class DeckPdfService
{
    private readonly HttpClient _http;
    private readonly PdfFillerService _filler = new();
    private byte[]? _templateCache;
    private bool _fontsRegistered;

    public DeckPdfService(HttpClient http)
    {
        _http = http;
    }

    public async Task<(byte[] Pdf, List<string> Warnings)> GenerateAsync(Deck deck, DeckMetadata metadata)
    {
        await EnsureFontsAsync();
        var template = await GetTemplateAsync();
        var pdf = _filler.Fill(template, deck, metadata, out var warnings);
        return (pdf, warnings);
    }

    private async Task<byte[]> GetTemplateAsync()
    {
        if (_templateCache is not null) return _templateCache;
        _templateCache = await _http.GetByteArrayAsync("assets/decklist-template.pdf");
        return _templateCache;
    }

    private async Task EnsureFontsAsync()
    {
        if (_fontsRegistered) return;
        var regular = await _http.GetByteArrayAsync("assets/Roboto-Regular.ttf");
        var bold = await _http.GetByteArrayAsync("assets/Roboto-Bold.ttf");
        GlobalFontSettings.FontResolver = new RobotoFontResolver(regular, bold);
        _fontsRegistered = true;
    }
}
