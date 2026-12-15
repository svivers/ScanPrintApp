namespace ScanPrintApp.Models.DataMatrix.GS1.UnholyMark;

public interface IOptionalField
{
    public FieldType Type { get; }
    public string AsString { get; }
}
