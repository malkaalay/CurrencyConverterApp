using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        private const int ExpandedWidth = 200;
        private const int CollapsedWidth = 90;

        private static readonly Color MenuColor = Color.FromArgb(23, 55, 94);
        private static readonly Color ActiveColor = Color.FromArgb(36, 107, 160);

        private readonly AppSession session;
        private PageForm currentPage;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(AppSession session)
            : this()
        {
            this.session = session;
        }

        /// <summary>يقرؤها Program ليعرف هل يعود إلى شاشة الدخول أم ينهي البرنامج.</summary>
        public bool LoggedOut { get; private set; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (session != null)
                OpenPage(new HomePage(), btnHome);
        }

        /// <summary>
        /// يقبل أي شاشة ترث PageForm، فلا يحتاج إلى معرفة نوعها الفعلي (Polymorphism).
        /// </summary>
        private void OpenPage(PageForm page, Button activeButton)
        {
            if (currentPage != null)
                currentPage.Dispose();
            currentPage = page;

            foreach (Control control in pnlMenu.Controls)
                control.BackColor = control == activeButton ? ActiveColor : MenuColor;

            page.OpenIn(pnlContent, session);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            bool expand = pnlMenu.Width == CollapsedWidth;
            pnlMenu.Width = expand ? ExpandedWidth : CollapsedWidth;

            foreach (Control control in pnlMenu.Controls)
            {
                if (control != btnMenu)
                    control.Visible = expand;
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenPage(new HomePage(), btnHome);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            OpenPage(new RatesPage(), btnRates);
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            OpenPage(new ConverterPage(), btnConverter);
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            FavoritesPage page = new FavoritesPage();
            page.PairChosen += FavoritesPage_PairChosen;
            OpenPage(page, btnFavorites);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            OpenPage(new HistoryPage(), btnHistory);
        }

        private void FavoritesPage_PairChosen(object sender, PairChosenEventArgs e)
        {
            // BeginInvoke يؤجل التبديل حتى ينتهي حدث النقر داخل شاشة المفضلة قبل إغلاقها
            BeginInvoke(new Action(() =>
                OpenPage(new ConverterPage(e.Pair.Item1, e.Pair.Item2), btnConverter)));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            session.Favorites.Clear();
            LoggedOut = true;
            Close();
        }
    }
}
