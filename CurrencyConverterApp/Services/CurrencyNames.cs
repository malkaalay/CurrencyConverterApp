using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    /// <summary>يربط رمز العملة باسمها العربي، لأن ملفات JSON تحتوي الرموز فقط.</summary>
    public static class CurrencyNames
    {
        private static readonly Dictionary<string, string> names = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        public static string GetName(string code)
        {
            string name;
            return names.TryGetValue(code, out name) ? name : code;
        }
    }
}
