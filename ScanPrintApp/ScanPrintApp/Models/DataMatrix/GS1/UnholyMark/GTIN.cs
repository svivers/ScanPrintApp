namespace ScanPrintApp.Models.DataMatrix.GS1.UnholyMark
{
    public class GTIN
    {
        public const int GTIN_LENGTH = 14;
        private readonly long m_gtin;

        private GTIN(long value)
        {
            m_gtin = value;
        }

        public long AsNumber => m_gtin;
        public string AsString => ToString();

        public static bool TryParse(string str, out GTIN? gtin)
        {
            if (str.Length != GTIN_LENGTH || !long.TryParse(str, out long value))
            {
                gtin = null;
                return false;
            }

            gtin = new GTIN(value);
            return true;
        }

        public static bool TryParse(long number, out GTIN? gtin)
        {
            if (number < 0 || number.ToString().Length > GTIN_LENGTH)
            {
                gtin = null;
                return false;
            }

            gtin = new GTIN(number);
            return true;
        }

        public override string ToString()
        {
            int length = m_gtin.ToString().Length;
            return m_gtin.ToString($"D{GTIN_LENGTH}");
        }
    }
}
