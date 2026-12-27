using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    /// <summary>
    /// الأب المشترك لكل الشاشات الداخلية (Inheritance).
    /// ليس abstract لأن مصمم Visual Studio يحتاج إلى إنشاء كائن منه.
    /// </summary>
    public partial class PageForm : Form
    {
        public PageForm()
        {
            InitializeComponent();
        }

        protected AppSession Session { get; private set; }

        /// <summary>كل شاشة ترجع عنوانها الخاص (Polymorphism).</summary>
        protected virtual string PageTitle
        {
            get { return string.Empty; }
        }

        /// <summary>كل شاشة تملأ بياناتها بطريقتها (Polymorphism).</summary>
        protected virtual void LoadPage()
        {
        }

        /// <summary>يعرض الشاشة داخل Panel بدلاً من نافذة مستقلة.</summary>
        public void OpenIn(Panel container, AppSession session)
        {
            Session = session;
            lblTitle.Text = PageTitle;

            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            container.Controls.Add(this);
            Show();
            LoadPage();
        }
    }
}
