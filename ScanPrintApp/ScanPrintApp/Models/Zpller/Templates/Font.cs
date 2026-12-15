using System.Text;

namespace ScanPrintApp.Models.Zpller.Templates;

public class Font
{
    private readonly int m_height;
    private readonly int m_width;
    private readonly FontType m_type;

    public Font(FontType type, int height, int width)
    {
        m_height = height;
        m_width = width;
        m_type = type;
    }

    public void Append(StringBuilder builder)
    {
        builder.Append(Zpl.DECLARE_FONT);
        builder.Append(m_type.AsString);
        builder.Append(Zpl.PARAM_SEPARATOR);
        builder.Append(m_height);
        builder.Append(Zpl.PARAM_SEPARATOR);
        builder.Append(m_width);
    }
}
