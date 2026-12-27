using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>عقد (Interface) لأي قارئ أسعار، مهما كان نوع الملف.</summary>
    public interface IRateReader
    {
        DailyRates Read(string path);
    }
}
