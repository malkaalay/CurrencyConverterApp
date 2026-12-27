using System;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterPage : PageForm
    {
        private readonly string initialFrom = "USD";
        private readonly string initialTo = "ILS";
        private DailyRates latest;
        private bool isLoading;

        public ConverterPage()
        {
            InitializeComponent();
        }

        /// <summary>يُستخدم عند فتح الشاشة من المفضلة بزوج محدد.</summary>
        public ConverterPage(string from, string to)
            : this()
        {
            initialFrom = from;
            initialTo = to;
        }

        protected override string PageTitle
        {
            get { return "تحويل العملات"; }
        }

        protected override void LoadPage()
        {
            latest = Session.Archive.Latest;
            if (latest == null)
            {
                lblDate.Text = "لا توجد أسعار. استورد ملفات JSON من شاشة أسعار العملات.";
                btnConvert.Enabled = btnSwap.Enabled = btnAddFavorite.Enabled = false;
                return;
            }

            lblDate.Text = "أحدث تاريخ للأسعار: " + TextFormat.Date(latest.Date);

            isLoading = true; // يمنع الحساب قبل اكتمال تعبئة القائمتين
            foreach (string code in latest.GetCodes())
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }
            cmbFrom.SelectedItem = initialFrom;
            cmbTo.SelectedItem = initialTo;
            isLoading = false;

            UpdateResult();
        }

        /// <summary>يحسب ويعرض الناتج. يعيد رسالة الخطأ، أو null عند النجاح.</summary>
        private string UpdateResult()
        {
            txtResult.Clear();
            lblRate.Text = string.Empty;

            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;
            if (from == null || to == null)
                return "اختر العملتين أولاً.";

            lblRate.Text = "1 " + from + " = " +
                TextFormat.Number(Session.Converter.GetUnitRate(from, to, latest), 6) + " " + to;

            decimal amount;
            if (!TextFormat.TryParseAmount(txtAmount.Text, out amount))
                return "أدخل مبلغاً رقمياً صحيحاً غير سالب.";

            try
            {
                decimal result = Session.Converter.Convert(amount, from, to, latest);
                txtResult.Text = TextFormat.Number(result, 4) + " " + to;
                return null;
            }
            catch (OverflowException)
            {
                return "المبلغ كبير جداً.";
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            string error = UpdateResult();
            if (error != null)
            {
                Messages.Warning(error);
                txtAmount.Focus();
            }
        }

        /// <summary>حدث مشترك للمبلغ والقائمتين: يحدث الناتج مباشرة دون رسائل مزعجة.</summary>
        private void Input_Changed(object sender, EventArgs e)
        {
            if (!isLoading && latest != null)
                UpdateResult();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            isLoading = true;
            object from = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = from;
            isLoading = false;
            UpdateResult();
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;
            if (from == null || to == null)
                Messages.Warning("اختر العملتين أولاً.");
            else if (from == to)
                Messages.Warning("اختر عملتين مختلفتين.");
            else if (Session.Favorites.Add(from, to))
                Messages.Info("تمت إضافة الزوج إلى المفضلة.");
            else
                Messages.Info("هذا الزوج موجود في المفضلة مسبقاً.");
        }
    }
}
