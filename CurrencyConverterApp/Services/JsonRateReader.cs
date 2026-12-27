using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>يرث RateFileReader وينفذ تحليل تنسيق JSON فقط.</summary>
    public class JsonRateReader : RateFileReader
    {
        /// <summary>شكل ملف JSON. أسماء الخصائص تطابق أسماء الحقول في الملف.</summary>
        private class RateFile
        {
            public string date { get; set; }
            public string @base { get; set; }
            public Dictionary<string, decimal> rates { get; set; }
        }

        protected override DailyRates Parse(string text)
        {
            RateFile file;
            try
            {
                file = new JavaScriptSerializer().Deserialize<RateFile>(text);
            }
            catch (Exception ex)
            {
                // المكتبة ترمي أنواعاً مختلفة من الأخطاء بحسب مكان الخلل في النص
                throw new FormatException("محتوى JSON غير صالح.", ex);
            }

            if (file == null)
                throw new FormatException("الملف فارغ.");

            DateTime date;
            if (!DateTime.TryParseExact(file.date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date))
                throw new FormatException("التاريخ غير صالح، والصيغة المطلوبة yyyy-MM-dd.");

            if (file.@base != DailyRates.BaseCurrency)
                throw new FormatException("العملة المرجعية يجب أن تكون USD.");

            return new DailyRates(date, file.rates);
        }
    }
}
