using System;

namespace ScanPrintApp.Models.DataMatrix.GS1.UnholyMark
{
    // Link to source:
    // https://markirovka.ru/knowledge/lekarstva/poleznaya-info-mdlp/dopustimye-simvoly-v-km-kakie-simvoly-dopustimy-v-kode-markirovki
    // A-Z
    // a-z
    // 0-9
    // !"%&’()*+,-./_:;=<>?

    // ASCII ranges:
    // 33-34 = !-" = 0x21-0x22
    // 37-47 = %-/ = 0x25-0x2F
    // 58-63 = :-? = 0x3A-0x3F
    // 95 = _ = 0x5F

    public static class AllowedCharacters
    {
        private const char UPPERCASE_START = 'A';
        private const char UPPERCASE_END = 'Z';
        private const char LOWERCASE_START = 'a';
        private const char LOWERCASE_END = 'z';
        private const char NUMBERS_START = '0';
        private const char NUMBERS_END = '9';
        private const char SPECIAL_RANGE_1_START = '\u0025';
        private const char SPECIAL_RANGE_1_END = '\u002F';
        private const char SPECIAL_RANGE_2_START = '\u003A';
        private const char SPECIAL_RANGE_2_END = '\u003F';
        private const char SPECIAL_1 = '\u005F';
        private const char SPECIAL_2 = '\u0021';
        private const char SPECIAL_3 = '\u0022';

        public static bool IsAllowed(ReadOnlySpan<char> str)
        {
            for (int i = 0; i < str.Length; i++)
                if (!IsAllowed(str[i]))
                    return false;
            
            return true;
        }

        public static bool IsAllowed(string str)
        {
            for (int i = 0; i < str.Length; i++)
                if (!IsAllowed(str[i]))
                    return false;

            return true;
        }

        public static bool IsAllowed(char c)
        {
            return IsUpperCase(c) || IsLowerCase(c) || IsNumber(c) || IsSpecial(c);
        }

        private static bool IsUpperCase(char c)
        {
            return UPPERCASE_START <= c && c <= UPPERCASE_END;
        }

        private static bool IsLowerCase(char c)
        {
            return LOWERCASE_START <= c && c <= LOWERCASE_END;
        }

        private static bool IsNumber(char c)
        {
            return NUMBERS_START <= c && c <= NUMBERS_END;
        }

        private static bool IsSpecial(char c)
        {
            return SPECIAL_RANGE_1_START <= c && c <= SPECIAL_RANGE_1_END
                || SPECIAL_RANGE_2_START <= c && c <= SPECIAL_RANGE_2_END
                || c == SPECIAL_1 || c == SPECIAL_2 || c == SPECIAL_3;
        }
    }
}
