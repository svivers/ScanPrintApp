namespace ScanPrintApp.Models.Zpller;

public static class Zpl
{
    public const string ZPL_START = "^XA";
    public const string ZPL_END = "^XZ";
    public const string FIELD_POSITION = "^FO"; // ^FO x,y,alignment (better left unspecified)
    public const string FIELD_VALUE = "^FD"; // ^FS string
    public const string FIELD_END = "^FS";
    public const string TEXT_BLOCK = "^FB";
    public const string FIELD_DATA_MATRIX = "^BX"; // ^BX orientation, individualSquareSize, errorCorrection (0, ECC50, ECC80, ECC100, ECC140, ECC200), columnsToEncode, rowsToEncode (better leave those undefined), formatID (better undefined), escapeSequenceControlCharacter
    public const string DECLARE_HEX_REPLACE = "^FH#";
    public const string ESCAPE_SEQUENCE = "@";
    public const string FNC1 = "@1";
    public const string HEX_GS = "#1d";
    public const string DECLARE_ORIENTATION = "^FW";
    public const string DECLARE_DEFAULT_FONT = "^CF"; //^CFfontName,height,width
    public const string DECLARE_FONT = "^A"; //^A fontName, height, width
    public const string PARAM_SEPARATOR = ",";
    public const string PARAM_FONT_DEFAULT = "A";
    public const string PARAM_FONT_BOLD = "0";
    public const string PARAM_ORIENTATION_NORMAL = "N";
    public const string PARAM_ORIENTATION_90 = "R";
    public const string PARAM_ORIENTATION_INVERSE = "I";
    public const string PARAM_ORIENTATION_270 = "B";
}