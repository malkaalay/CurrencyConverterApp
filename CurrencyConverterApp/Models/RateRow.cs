namespace CurrencyConverterApp.Models
{
    /// <summary>صف واحد في جدول الأسعار. أسماء الخصائص مرتبطة بأعمدة DataGridView.</summary>
    public class RateRow
    {
        public RateRow(string code, string name, decimal rate)
        {
            Code = code;
            Name = name;
            Rate = rate;
        }

        public string Code { get; private set; }
        public string Name { get; private set; }
        public decimal Rate { get; private set; }
    }
}
