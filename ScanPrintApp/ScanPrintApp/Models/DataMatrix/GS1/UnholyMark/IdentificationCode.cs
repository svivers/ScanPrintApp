using System;

namespace ScanPrintApp.Models.DataMatrix.GS1.UnholyMark
{
    public class IdentificationCode
    {
        private readonly GTIN m_gtin;
        private readonly SerialNumber m_serial;

        public IdentificationCode(GTIN gtin, SerialNumber serial)
        {
            if (gtin == null)
                throw new ArgumentNullException(nameof(gtin));

            if (serial == null)
                throw new ArgumentNullException(nameof(serial));

            m_gtin = gtin;
            m_serial = serial;
        }

        public GTIN GTIN => m_gtin;
        public SerialNumber Serial => m_serial;
    }
}
