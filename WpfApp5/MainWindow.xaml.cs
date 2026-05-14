using System;
using System.Windows;
using System.Windows.Controls;
using WpfApp5.pages; 

namespace WpfApp5
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CheckRolePermissions();
            MainFrame.Navigate(new CatalogPage());
        }

        private void CheckRolePermissions()
        {
            if (Core.CurrentUser == null) return;

            BtnAdminPanel.Visibility = Core.CurrentUser.RoleId == 3 ? Visibility.Visible : Visibility.Collapsed;
            BtnAuthorPanel.Visibility = Core.CurrentUser.RoleId == 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            switch (btn.Name)
            {
                case "BtnLists": 
                    MainFrame.Navigate(new pages.ListsPage());
                    break;
            }

            switch (btn.Name)
            {
                case "BtnCatalog":
                    MainFrame.Navigate(new CatalogPage());
                    break;
                case "BtnProfile":
                    MainFrame.Navigate(new ProfilePage());
                    break;
                case "BtnAdminPanel":
                    MainFrame.Navigate(new AdminPage());
                    break;
                case "BtnAuthorPanel": 
                    MainFrame.Navigate(new AuthorPage());
                    break;
                case "BtnLists": 
                    MainFrame.Navigate(new ListsPage());
                    break;
                case "BtnExit":
                    Core.CurrentUser = null;
                    new LoginWindow().Show();
                    this.Close();
                    break;
            }
        }
    }
}