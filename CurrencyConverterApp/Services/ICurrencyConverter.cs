using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public interface ICurrencyConverter
    {
        /// <summary>سعر وحدة واحدة من العملة المصدر بالعملة الهدف.</summary>
        decimal GetUnitRate(string from, string to, DailyRates rates);

        decimal Convert(decimal amount, string from, string to, DailyRates rates);
    }
}
