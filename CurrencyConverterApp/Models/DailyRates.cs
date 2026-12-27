using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    /// <summary>
    /// أسعار يوم واحد مقابل الدولار. البيانات خاصة (private) ولا تتغير بعد الإنشاء،
    /// ولا يمكن إنشاء كائن ببيانات غير صالحة (Encapsulation).
    /// </summary>
    public class DailyRates
    {
        public const string BaseCurrency = "USD";

        private readonly Dictionary<string, decimal> rates;

        public DailyRates(DateTime date, Dictionary<string, decimal> rates)
        {
            if (rates == null || rates.Count == 0)
                throw new ArgumentException("لا توجد أسعار في البيانات.");

            this.rates = new Dictionary<string, decimal>();
            foreach (KeyValuePair<string, decimal> item in rates)
            {
                string code = item.Key.Trim().ToUpperInvariant();
                if (code.Length != 3)
                    throw new ArgumentException("رمز العملة غير صالح: " + item.Key);
                if (item.Value <= 0)
                    throw new ArgumentException("سعر العملة " + code + " يجب أن يكون أكبر من صفر.");
                if (this.rates.ContainsKey(code))
                    throw new ArgumentException("العملة مكررة: " + code);
                this.rates.Add(code, item.Value);
            }

            decimal usd;
            if (!this.rates.TryGetValue(BaseCurrency, out usd) || usd != 1m)
                throw new ArgumentException("يجب أن يكون الدولار USD موجوداً بسعر 1.");

            Date = date.Date;
        }

        public DateTime Date { get; private set; }

        public int Count
        {
            get { return rates.Count; }
        }

        /// <summary>نسخة من الرموز، فلا يستطيع المستدعي تعديل القاموس الداخلي.</summary>
        public List<string> GetCodes()
        {
            return new List<string>(rates.Keys);
        }

        public bool Contains(string code)
        {
            return code != null && rates.ContainsKey(code);
        }

        public decimal GetRate(string code)
        {
            if (!Contains(code))
                throw new ArgumentException("العملة غير متوفرة: " + code);
            return rates[code];
        }
    }
}
