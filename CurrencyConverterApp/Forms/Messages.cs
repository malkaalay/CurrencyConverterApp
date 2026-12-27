using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    /// <summary>رسائل موحدة تُعرض من اليمين إلى اليسار.</summary>
    public static class Messages
    {
        private const string Caption = "نظام تحويل العملات";

        public static void Info(string text)
        {
            Show(text, MessageBoxIcon.Information);
        }

        public static void Warning(string text)
        {
            Show(text, MessageBoxIcon.Warning);
        }

        private static void Show(string text, MessageBoxIcon icon)
        {
            MessageBox.Show(text, Caption, MessageBoxButtons.OK, icon, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }
    }
}
