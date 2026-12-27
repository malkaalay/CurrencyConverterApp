using System;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>منطق التحويل، وهو منفصل تماماً عن الواجهة وأحداث الأزرار.</summary>
    public class CurrencyConverter : ICurrencyConverter
    {
        public decimal GetUnitRate(string from, string to, DailyRates rates)
        {
            return Convert(1m, from, to, rates);
        }

        /// <summary>الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر)</summary>
        public decimal Convert(decimal amount, string from, string to, DailyRates rates)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً.");

            // الضرب قبل القسمة يعطي النتيجة نفسها ويقلل خطأ التقريب
            return amount * rates.GetRate(to) / rates.GetRate(from);
        }
    }
}
