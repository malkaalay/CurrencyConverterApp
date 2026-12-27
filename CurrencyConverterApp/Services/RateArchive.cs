using System;
using System.Collections.Generic;
using System.IO;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// أرشيف الأسعار في الذاكرة. SortedList يبقي الأيام مرتبة حسب التاريخ تلقائياً.
    /// </summary>
    public class RateArchive
    {
        private readonly SortedList<DateTime, DailyRates> days = new SortedList<DateTime, DailyRates>();
        private readonly IRateReader reader;

        public RateArchive(IRateReader reader)
        {
            this.reader = reader;
        }

        public bool IsEmpty
        {
            get { return days.Count == 0; }
        }

        /// <summary>أحدث يوم هو آخر عنصر لأن القائمة مرتبة تصاعدياً.</summary>
        public DailyRates Latest
        {
            get { return IsEmpty ? null : days.Values[days.Count - 1]; }
        }

        public List<DateTime> GetDates()
        {
            return new List<DateTime>(days.Keys);
        }

        public List<DailyRates> GetDays()
        {
            return new List<DailyRates>(days.Values);
        }

        public DailyRates GetDay(DateTime date)
        {
            DailyRates day;
            return days.TryGetValue(date.Date, out day) ? day : null;
        }

        public ImportResult LoadFolder(string folder)
        {
            if (!Directory.Exists(folder))
                return new ImportResult();
            return Import(Directory.GetFiles(folder, "*.json"));
        }

        /// <summary>الملف الفاشل لا يوقف بقية الملفات. والتاريخ الموجود يُستبدل بالأحدث استيراداً.</summary>
        public ImportResult Import(IEnumerable<string> paths)
        {
            ImportResult result = new ImportResult();
            foreach (string path in paths)
            {
                try
                {
                    DailyRates day = reader.Read(path);
                    days[day.Date] = day;
                    result.LoadedCount++;
                }
                catch (RateFileException ex)
                {
                    result.Errors.Add(ex.Message);
                }
            }
            return result;
        }
    }
}
