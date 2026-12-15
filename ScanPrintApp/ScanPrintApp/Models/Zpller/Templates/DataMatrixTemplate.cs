using System;
using System.Text;

namespace ScanPrintApp.Models.Zpller.Templates;

public class DataMatrixTemplate : IFieldTemplate
{
    private const int ERROR_CORRECTION = 200;
    private readonly int m_squareSize;
    private readonly Position m_position;
    private readonly Orientation m_orientation;
    private readonly Func<string> GetMatrixData;

    public DataMatrixTemplate(Func<string> getMatrixData, Position position, Orientation orientation, int squareSize)
    {
        m_position = position;
        m_squareSize = squareSize;
        m_orientation = orientation;
        GetMatrixData = getMatrixData;
    }

    public void Append(StringBuilder builder)
    {
        m_position.Append(builder);
        builder.Append(Zpl.DECLARE_HEX_REPLACE);
        // field
        builder.Append(Zpl.FIELD_DATA_MATRIX);
        builder.Append(m_orientation.AsString);
        builder.Append(Zpl.PARAM_SEPARATOR);
        builder.Append(m_squareSize);
        builder.Append(Zpl.PARAM_SEPARATOR);
        builder.Append(ERROR_CORRECTION);
        builder.Append(Zpl.PARAM_SEPARATOR);
        // columns to encode
        builder.Append(Zpl.PARAM_SEPARATOR);
        // rows to encode
        builder.Append(Zpl.PARAM_SEPARATOR);
        // formatId
        builder.Append(Zpl.PARAM_SEPARATOR);
        builder.Append(Zpl.ESCAPE_SEQUENCE); // aka hex shit
        // finally DM code itself
        builder.Append(Zpl.FIELD_VALUE);
        builder.Append(Zpl.FNC1);
        builder.Append(GetMatrixData());
        builder.Replace("\u001D", Zpl.HEX_GS);
        builder.Append(Zpl.FIELD_END);
    }
}
