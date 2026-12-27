using System;

namespace CurrencyConverterApp.Forms
{
    /// <summary>بيانات الحدث الذي ترسله شاشة المفضلة إلى النافذة الرئيسية.</summary>
    public class PairChosenEventArgs : EventArgs
    {
        public PairChosenEventArgs(Tuple<string, string> pair)
        {
            Pair = pair;
        }

        public Tuple<string, string> Pair { get; private set; }
    }
}
