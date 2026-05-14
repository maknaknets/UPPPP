using System.Linq;
using System.Windows;

namespace WpfApp5
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = PbPassword.Password.Trim();

            var user = Core.DB.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == password);

            if (user != null)
            {
                if (user.IsFrozen == true)
                {
                    MessageBox.Show($"Аккаунт заморожен: {user.FreezeReason}", "Доступ закрыт");
                    return;
                }

                Core.CurrentUser = user;
                new MainWindow().Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }
    }
}