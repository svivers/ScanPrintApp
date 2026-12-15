using System;
using System.Text;

namespace ScanPrintApp.Models.DataMatrix.GS1.UnholyMark
{
    public class CryptoTail
    {
        private readonly string m_key;
        private readonly string m_value;
        private readonly bool m_isShort;

        public static CryptoTail CreateShort(string key) => new CryptoTail(key, string.Empty, true);
        public static CryptoTail CreateFull(string key, string value) => new CryptoTail(key, value, false);

        private CryptoTail(string key, string value, bool isShort)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Null or empty", nameof(key));

            if (!isShort && string.IsNullOrEmpty(value))
                throw new ArgumentException("Null or empty", nameof(value));

            if (!AllowedCharacters.IsAllowed(key))
                throw new ArgumentException("Illegal characters", nameof(key));

            if (!AllowedCharacters.IsAllowed(value))
                throw new ArgumentException("Illegal characters", nameof(value));

            m_key = key;
            m_value = value;
            m_isShort = isShort;
        }

        public string KeyAsString => m_key;
        public string ValueAsString => IsFull ? m_value : throw new InvalidOperationException("Can not access value of a short key");
        public byte[] RawKey => Encode(m_key);
        public byte[] RawValue => IsFull ? Encode(m_value) : throw new InvalidOperationException("Can not access value of a short key");
        public bool IsShort => m_isShort;
        public bool IsFull => !m_isShort;

        // just in case dunno
        public static byte[] Encode(string value) => Encoding.UTF8.GetBytes(value);
        public static string Decode(byte[] value) => Encoding.UTF8.GetString(value);
    }
}
