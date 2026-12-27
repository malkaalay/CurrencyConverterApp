using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    /// <summary>أزواج العملات المفضلة. تبقى في الذاكرة فقط ولا تُحفظ في ملف.</summary>
    public class FavoritesService
    {
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();

        public List<Tuple<string, string>> GetAll()
        {
            return new List<Tuple<string, string>>(pairs);
        }

        /// <summary>يعيد false إذا كان الزوج موجوداً مسبقاً.</summary>
        public bool Add(string from, string to)
        {
            // Tuple يقارن القيم لا المراجع، لذلك تكفي Contains لمنع التكرار
            Tuple<string, string> pair = Tuple.Create(from, to);
            if (pairs.Contains(pair))
                return false;
            pairs.Add(pair);
            return true;
        }

        public void Remove(Tuple<string, string> pair)
        {
            pairs.Remove(pair);
        }

        public void Clear()
        {
            pairs.Clear();
        }
    }
}
