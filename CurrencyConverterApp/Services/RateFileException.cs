using System;

namespace CurrencyConverterApp.Services
{
    /// <summary>خطأ في قراءة ملف أسعار، ورسالته عربية وجاهزة للعرض.</summary>
    public class RateFileException : Exception
    {
        public RateFileException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
