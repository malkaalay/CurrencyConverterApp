using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesPage : PageForm
    {
        public RatesPage()
        {
            InitializeComponent();
            dgvRates.AutoGenerateColumns = false;
        }

        protected override string PageTitle
        {
            get { return "أسعار العملات اليومية"; }
        }

        protected override void LoadPage()
        {
            FillDates();
        }

        /// <summary>يملأ قائمة التواريخ (الأحدث أولاً) ثم يختار الأحدث.</summary>
        private void FillDates()
        {
            List<DateTime> dates = Session.Archive.GetDates();
            dates.Reverse();

            cmbDate.Items.Clear();
            foreach (DateTime date in dates)
                cmbDate.Items.Add(date);

            if (cmbDate.Items.Count > 0)
                cmbDate.SelectedIndex = 0; // يطلق SelectedIndexChanged فيمتلئ الجدول
            else
                lblInfo.Text = "لا توجد أسعار. استورد ملفات JSON أولاً.";
        }

        private void cmbDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDate.SelectedItem == null)
                return;

            DailyRates day = Session.Archive.GetDay((DateTime)cmbDate.SelectedItem);
            List<RateRow> rows = new List<RateRow>();
            foreach (string code in day.GetCodes())
                rows.Add(new RateRow(code, CurrencyNames.GetName(code), day.GetRate(code)));

            dgvRates.DataSource = rows;
            lblInfo.Text = "عدد العملات: " + day.Count + "   |   تاريخ البيانات: " + TextFormat.Date(day.Date);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (dlgImport.ShowDialog() != DialogResult.OK)
                return;

            ImportResult result = Session.Archive.Import(dlgImport.FileNames);
            FillDates();

            string message = "عدد الملفات المستوردة بنجاح: " + result.LoadedCount;
            if (result.Errors.Count == 0)
                Messages.Info(message);
            else
                Messages.Warning(message + "\n\nملفات لم تُستورد:\n" + string.Join("\n", result.Errors));
        }
    }
}
