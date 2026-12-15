using System;

namespace ScanPrintApp.Models.DataMatrix.GS1.UnholyMark
{
    public class SerialNumber
    {
        private readonly string m_value;

        public SerialNumber(string serial)
        {
            if (string.IsNullOrEmpty(serial))
                throw new ArgumentException("Null or empty", nameof(serial));

            if (!AllowedCharacters.IsAllowed(serial))
                throw new ArgumentException("Illegal characters", nameof(serial));

            m_value = serial;
        }

        public string AsString => m_value;
    }
}
