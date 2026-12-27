using System;
using System.Collections.Generic;
using System.Linq;

namespace CurrencyConverterApp.Models
{
    /// <summary>إحصاءات الفترة: عدد الأيام وأدنى سعر وأعلى سعر والمتوسط الحسابي.</summary>
    public class HistoryStatistics
    {
        public HistoryStatistics(List<HistoryPoint> points)
        {
            if (points == null || points.Count == 0)
                throw new ArgumentException("لا توجد بيانات لحساب الإحصاءات.");

            Days = points.Count;
            Minimum = points.Min(p => p.Rate);
            Maximum = points.Max(p => p.Rate);
            Average = points.Average(p => p.Rate);
        }

        public int Days { get; private set; }
        public decimal Minimum { get; private set; }
        public decimal Maximum { get; private set; }
        public decimal Average { get; private set; }
    }
}
