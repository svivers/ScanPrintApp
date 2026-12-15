using System.Text;

namespace ScanPrintApp.Models.Zpller.Templates;

public class Position
{
    private readonly int m_x;
    private readonly int m_y;

    public Position(int x, int y)
    {
        m_x = x;
        m_y = y;
    }

    public void Append(StringBuilder builder)
    {
        builder.Append(Zpl.FIELD_POSITION);
        builder.Append(m_x);
        builder.Append(Zpl.PARAM_SEPARATOR);
        builder.Append(m_y);
    }
}
