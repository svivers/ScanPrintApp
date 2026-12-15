using System;
using System.Text;

namespace ScanPrintApp.Models.Zpller.Templates;

public class TextFieldTemplate : IFieldTemplate
{
    private readonly Position m_position;
    private readonly Font m_font;
    private readonly Func<string> GetFieldData;
    private readonly int m_width;

    public TextFieldTemplate(Func<string> getFieldData, Position position, Font font, int width)
    {
        m_position = position;
        m_font = font;
        GetFieldData = getFieldData;
        m_width = width;
    }

    public void Append(StringBuilder builder)
    {
        m_position.Append(builder);
        m_font.Append(builder);
        builder.Append(Zpl.TEXT_BLOCK);
        builder.Append(m_width);
        builder.Append(Zpl.PARAM_SEPARATOR);
        builder.Append(4);
        builder.Append(Zpl.FIELD_VALUE);
        builder.Append(GetFieldData());
        builder.Append(Zpl.FIELD_END);
    }
}
