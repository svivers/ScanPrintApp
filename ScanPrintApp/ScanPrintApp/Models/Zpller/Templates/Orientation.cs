namespace ScanPrintApp.Models.Zpller.Templates;

public readonly struct Orientation
{
    private readonly string m_value;

    public static Orientation Normal => new Orientation(Zpl.PARAM_ORIENTATION_NORMAL);
    public static Orientation Inverse => new Orientation(Zpl.PARAM_ORIENTATION_INVERSE);
    public static Orientation Right => new Orientation(Zpl.PARAM_ORIENTATION_90);
    public static Orientation Left => new Orientation(Zpl.PARAM_ORIENTATION_270);

    private Orientation(string value) => m_value = value;

    public string AsString => m_value;
}

