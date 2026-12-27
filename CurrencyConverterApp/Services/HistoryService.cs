using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>يستخرج أسعار عملة واحدة خلال فترة زمنية.</summary>
    public class HistoryService
    {
        private readonly RateArchive archive;

        public HistoryService(RateArchive archive)
        {
            this.archive = archive;
        }

        /// <summary>النتيجة مرتبة زمنياً. الأيام الناقصة تُترك ولا تُخترع لها قيم.</summary>
        public List<HistoryPoint> GetPoints(string code, DateTime from, DateTime to)
        {
            if (from.Date > to.Date)
                throw new ArgumentException("تاريخ البداية يجب أن يسبق تاريخ النهاية أو يساويه.");

            List<HistoryPoint> points = new List<HistoryPoint>();
            foreach (DailyRates day in archive.GetDays())
            {
                if (day.Date >= from.Date && day.Date <= to.Date && day.Contains(code))
                    points.Add(new HistoryPoint(day.Date, day.GetRate(code)));
            }
            return points;
        }

        /// <summary>كل العملات الموجودة في أي يوم، باستثناء الدولار.</summary>
        public List<string> GetCurrencies()
        {
            List<string> codes = new List<string>();
            foreach (DailyRates day in archive.GetDays())
            {
                foreach (string code in day.GetCodes())
                {
                    if (code != DailyRates.BaseCurrency && !codes.Contains(code))
                        codes.Add(code);
                }
            }
            return codes;
        }
    }
}
