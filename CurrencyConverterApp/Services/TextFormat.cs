using System;
using System.Globalization;

namespace CurrencyConverterApp.Services
{
    /// <summary>تنسيق التواريخ والأرقام وقراءة المبالغ بطريقة موحدة في كل الشاشات.</summary>
    public static class TextFormat
    {
        public const string DatePattern = "dd-MM-yyyy";

        // علامة اتجاه غير مرئية تمنع انعكاس أجزاء التاريخ داخل النص العربي
        private const string LeftToRightMark = "\u200E";

        public static string Date(DateTime date)
        {
            return LeftToRightMark + date.ToString(DatePattern, CultureInfo.InvariantCulture) + LeftToRightMark;
        }

        public static string Number(decimal value, int decimals)
        {
            return value.ToString("F" + decimals, CultureInfo.InvariantCulture);
        }

        /// <summary>يقبل الأرقام العربية والإنجليزية، ويرفض النصوص والقيم السالبة.</summary>
        public static bool TryParseAmount(string text, out decimal amount)
        {
            char[] chars = text.Trim().ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] >= '\u0660' && chars[i] <= '\u0669')
                    chars[i] = (char)('0' + (chars[i] - '\u0660'));
                else if (chars[i] == '\u066B')
                    chars[i] = '.';
            }
            return decimal.TryParse(new string(chars), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out amount);
        }
    }
}
