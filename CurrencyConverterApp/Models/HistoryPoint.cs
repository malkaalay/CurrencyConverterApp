using System;

namespace CurrencyConverterApp.Models
{
    /// <summary>نقطة واحدة في الرسم البياني: تاريخ وسعر.</summary>
    public class HistoryPoint
    {
        public HistoryPoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }

        public DateTime Date { get; private set; }
        public decimal Rate { get; private set; }
    }
}
