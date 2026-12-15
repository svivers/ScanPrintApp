namespace ScanPrintApp.Models.Zpller.Templates;

public readonly struct FontType
{
    private readonly string m_value;

    public static FontType Default => new FontType(Zpl.PARAM_FONT_DEFAULT);
    public static FontType Bold => new FontType(Zpl.PARAM_FONT_BOLD);

    private FontType(string value) => m_value = value;

    public string AsString => m_value;
}
