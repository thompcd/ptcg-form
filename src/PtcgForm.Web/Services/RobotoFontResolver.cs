using PdfSharpCore.Fonts;

namespace PtcgForm.Web.Services;

public sealed class RobotoFontResolver : IFontResolver
{
    private readonly byte[] _regular;
    private readonly byte[] _bold;

    public RobotoFontResolver(byte[] regular, byte[] bold)
    {
        _regular = regular;
        _bold = bold;
    }

    public string DefaultFontName => "Roboto";

    public byte[] GetFont(string faceName) => faceName switch
    {
        "Roboto#b" => _bold,
        _ => _regular,
    };

    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        return isBold
            ? new FontResolverInfo("Roboto#b")
            : new FontResolverInfo("Roboto#");
    }
}
