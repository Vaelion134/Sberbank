using System.Windows;

namespace Sberbank
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoginBox.Focus();
        }

        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string pass = PassBox.Password;
            Window next = null;

            if (login == "admin" && pass == "12345") next = new AdminWindow();
            if (login == "Buh" && pass == "123") next = new AccountantWindow();
            if (login == "cred" && pass == "123456") next = new CreditWindow();

            if (next == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }
            next.Show();
            Close();
        }
    }
}
