namespace ScanPrintApp.Models.DataMatrix.GS1.UnholyMark;
public readonly struct FieldType
{
    private readonly string m_ai;
    private readonly bool m_isOptional;

    public static FieldType GTIN => new FieldType(AI.GTIN, false);
    public static FieldType Serial => new FieldType(AI.SERIAL, false);
    public static FieldType CryptoKey => new FieldType(AI.CRYPTO_KEY, false);
    public static FieldType CryptoShort => new FieldType(AI.CRYPTO_SHORT, false);
    public static FieldType CryptoValue => new FieldType(AI.CRYPTO_VALUE, false);
    public static FieldType Weight => new FieldType(AI.WEIGHT, true);

    private FieldType(string ai, bool isOptional)
    {
        m_ai = ai;
        m_isOptional = isOptional;
    }

    public string Ai => m_ai;
    public bool IsOptional => m_isOptional;

    public static bool operator ==(FieldType a, FieldType b) => a.Ai == b.Ai;
    public static bool operator !=(FieldType a, FieldType b) => a.Ai != b.Ai;
}
