using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoryPage : PageForm
    {
        public HistoryPage()
        {
            InitializeComponent();
        }

        protected override string PageTitle
        {
            get { return "التحليل التاريخي مقابل الدولار"; }
        }

        protected override void LoadPage()
        {
            List<DateTime> dates = Session.Archive.GetDates();
            foreach (string code in Session.History.GetCurrencies())
                cmbCurrency.Items.Add(code);

            if (cmbCurrency.Items.Count == 0)
            {
                lblStats.Text = "لا توجد أسعار. استورد ملفات JSON من شاشة أسعار العملات.";
                btnShow.Enabled = false;
                return;
            }

            dtpFrom.Value = dates[0];
            dtpTo.Value = dates[dates.Count - 1];
            cmbCurrency.SelectedIndex = Math.Max(0, cmbCurrency.Items.IndexOf("ILS"));
            ShowChart();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowChart();
        }

        private void ShowChart()
        {
            chartRates.Series[0].Points.Clear();
            lblStats.Text = string.Empty;

            string code = (string)cmbCurrency.SelectedItem;
            List<HistoryPoint> points;
            try
            {
                points = Session.History.GetPoints(code, dtpFrom.Value, dtpTo.Value);
            }
            catch (ArgumentException ex)
            {
                Messages.Warning(ex.Message);
                return;
            }

            if (points.Count == 0)
            {
                Messages.Info("لا توجد بيانات للعملة " + code + " في هذه الفترة.");
                return;
            }

            HistoryStatistics stats = new HistoryStatistics(points);
            DrawPoints(points, stats);
            lblStats.Text = "عدد الأيام: " + stats.Days +
                "   |   أدنى: " + TextFormat.Number(stats.Minimum, 4) +
                "   |   أعلى: " + TextFormat.Number(stats.Maximum, 4) +
                "   |   المتوسط: " + TextFormat.Number(stats.Average, 4);
        }

        private void DrawPoints(List<HistoryPoint> points, HistoryStatistics stats)
        {
            // هامش فوق الخط وتحته، وله قيمة بديلة إذا كان السعر ثابتاً كل الأيام
            decimal margin = (stats.Maximum - stats.Minimum) * 0.2m;
            if (margin == 0)
                margin = stats.Maximum * 0.01m;

            Axis axisY = chartRates.ChartAreas[0].AxisY;
            axisY.Minimum = (double)(stats.Minimum - margin);
            axisY.Maximum = (double)(stats.Maximum + margin);

            // خط لكل يوم في الفترات القصيرة، وتحديد تلقائي في الطويلة
            Axis axisX = chartRates.ChartAreas[0].AxisX;
            double totalDays = (points[points.Count - 1].Date - points[0].Date).TotalDays;
            axisX.IntervalType = DateTimeIntervalType.Days;
            axisX.Interval = totalDays <= 10 ? 1 : 0;

            // إخفاء الهامش حتى لا تظهر على المحور أيام خارج البيانات
            axisX.IsMarginVisible = points.Count == 1;

            // عنصر Chart يعمل بالنوع double، والتحويل هنا للرسم فقط لا للحساب
            foreach (HistoryPoint point in points)
                chartRates.Series[0].Points.AddXY(point.Date, (double)point.Rate);
        }
    }
}
