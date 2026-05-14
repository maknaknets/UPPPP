using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp5.pages
{
    public partial class ListsPage : Page
    {
        public ListsPage()
        {
            InitializeComponent();
            UpdateData();
        }

        private void UpdateData(object sender = null, EventArgs e = null)
        {
            if (LBoxMyLists == null) return;

            // Исправлено: UserId вместо UserID (согласно схеме БД)
            int currentUserId = Core.CurrentUser.UserId;

            // Тянем данные из таблицы UserReadingLists
            // Исправлено: l.UserId вместо l.UserID
            var query = Core.DB.UserReadingLists
                .Where(l => l.UserId == currentUserId)
                .ToList();

            // Фильтр по типу списка из ComboBox
            if (ComboListType.SelectedIndex > 0)
            {
                if (ComboListType.SelectedItem is ComboBoxItem selectedItem)
                {
                    string selectedType = selectedItem.Content.ToString();
                    query = query.Where(l => l.ListType == selectedType).ToList();
                }
            }

            LBoxMyLists.ItemsSource = query;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var item = btn.Tag as UserReadingLists;

            if (item != null)
            {
                var res = MessageBox.Show("Удалить из списка?", "Внимание", MessageBoxButton.YesNo);
                if (res == MessageBoxResult.Yes)
                {
                    Core.DB.UserReadingLists.Remove(item);
                    Core.DB.SaveChanges();
                    UpdateData();
                }
            }
        }
    }
}