using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // تنسيق ثابت للأرقام والتواريخ مهما كانت لغة Windows
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            RateArchive archive = new RateArchive(new JsonRateReader());
            string folder = Path.Combine(Application.StartupPath, "Data");
            ImportResult result = archive.LoadFolder(folder);
            if (result.Errors.Count > 0)
                Messages.Warning("تعذر تحميل بعض ملفات الأسعار:\n" + string.Join("\n", result.Errors));

            // تتكرر الحلقة عند تسجيل الخروج، وتنتهي عند إغلاق إحدى النافذتين
            bool showLogin = true;
            while (showLogin)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                using (MainForm main = new MainForm(new AppSession(archive)))
                {
                    Application.Run(main);
                    showLogin = main.LoggedOut;
                }
            }
        }
    }
}
