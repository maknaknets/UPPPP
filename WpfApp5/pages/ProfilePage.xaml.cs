using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp5.models;

namespace WpfApp5.pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            if (Core.CurrentUser == null) return;

            TbLogin.Text = Core.CurrentUser.Login;

            // Предполагаем: 1 - Читатель, 2 - Автор, 3 - Админ
            string roleName = Core.CurrentUser.RoleId == 3 ? "Администратор" :
                             Core.CurrentUser.RoleId == 2 ? "Автор" : "Читатель";
            TbRole.Text = roleName;

            // Показываем блок заявки только для обычных читателей
            if (Core.CurrentUser.RoleId == 1)
            {
                AuthorRequestBlock.Visibility = Visibility.Visible;
            }
        }

        private void BtnSendRequest_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtReason.Text))
            {
                MessageBox.Show("Пожалуйста, укажите причину.");
                return;
            }

            // Создаем запись в AuthorRequests (как в твоей БД)
            var request = new AuthorRequests
            {
                UserId = Core.CurrentUser.UserId,
                Reason = TxtReason.Text.Trim(),
                CreatedAt = DateTime.Now,
                Status = "Pending"
            };

            Core.DB.AuthorRequests.Add(request);

            if (data.DbHelper.SaveChanges())
            {
                MessageBox.Show("Заявка отправлена на рассмотрение!");
                AuthorRequestBlock.Visibility = Visibility.Collapsed;
            }
        }
    }
}