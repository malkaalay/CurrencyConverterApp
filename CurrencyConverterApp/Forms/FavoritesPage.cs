using System;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesPage : PageForm
    {
        public FavoritesPage()
        {
            InitializeComponent();
            dgvFavorites.AutoGenerateColumns = false;
        }

        /// <summary>تعلن الشاشة عن اختيار زوج، والنافذة الرئيسية هي التي تنتقل.</summary>
        public event EventHandler<PairChosenEventArgs> PairChosen;

        protected override string PageTitle
        {
            get { return "التحويلات المفضلة"; }
        }

        protected override void LoadPage()
        {
            RefreshTable();
        }

        private void RefreshTable()
        {
            // العمودان مرتبطان بالخاصيتين Item1 وItem2 في Tuple
            dgvFavorites.DataSource = Session.Favorites.GetAll();
            bool hasRows = dgvFavorites.Rows.Count > 0;
            btnUse.Enabled = btnDelete.Enabled = hasRows;
            lblHint.Text = hasRows
                ? "انقر نقراً مزدوجاً على الصف لاستخدام الزوج"
                : "لا توجد أزواج مفضلة. أضفها من شاشة تحويل العملات.";
        }

        private Tuple<string, string> GetSelectedPair()
        {
            if (dgvFavorites.CurrentRow == null)
                return null;
            return dgvFavorites.CurrentRow.DataBoundItem as Tuple<string, string>;
        }

        private void UseSelectedPair()
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair == null)
                Messages.Warning("اختر زوجاً من الجدول أولاً.");
            else if (PairChosen != null)
                PairChosen(this, new PairChosenEventArgs(pair));
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // رقم الصف يساوي -1 عند النقر على رأس العمود
            if (e.RowIndex >= 0)
                UseSelectedPair();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair == null)
            {
                Messages.Warning("اختر زوجاً من الجدول أولاً.");
                return;
            }
            Session.Favorites.Remove(pair);
            RefreshTable();
        }
    }
}
