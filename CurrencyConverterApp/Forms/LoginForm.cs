using System;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly LoginService loginService = new LoginService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (loginService.IsValid(txtUserName.Text.Trim(), txtPassword.Text))
            {
                // تعيين DialogResult يغلق النافذة ويخبر Program بنجاح الدخول
                DialogResult = DialogResult.OK;
                return;
            }

            Messages.Warning("اسم المستخدم أو كلمة المرور غير صحيحة.");
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
