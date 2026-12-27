using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    /// <summary>نتيجة استيراد مجموعة ملفات: عدد الناجح ورسائل الملفات الفاشلة.</summary>
    public class ImportResult
    {
        public ImportResult()
        {
            Errors = new List<string>();
        }

        public int LoadedCount { get; set; }
        public List<string> Errors { get; private set; }
    }
}
