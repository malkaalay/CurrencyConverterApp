namespace CurrencyConverterApp.Services
{
    /// <summary>التحقق من بيانات الدخول التعليمية المحددة في وثيقة المشروع.</summary>
    public class LoginService
    {
        private const string UserName = "Admin";
        private const string Password = "123";

        public bool IsValid(string userName, string password)
        {
            return userName == UserName && password == Password;
        }
    }
}
