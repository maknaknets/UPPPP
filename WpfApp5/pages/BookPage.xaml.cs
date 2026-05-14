using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfApp5.pages
{
    public partial class BookPage : Page
    {
        private Books _currentBook;

        public BookPage(Books selectedBook)
        {
            InitializeComponent();
            _currentBook = selectedBook;
            DataContext = _currentBook;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void BtnSaveToList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка на наличие ComboBox в XAML (ошибка CS0103 на скриншоте)
                if (ComboListType == null || ComboListType.SelectedItem == null)
                {
                    MessageBox.Show("Выберите тип списка!");
                    return;
                }

                // Исправлено: UserId вместо UserID
                int currentUserId = Core.CurrentUser.UserId;
                string selectedType = (ComboListType.SelectedItem as ComboBoxItem).Content.ToString();

                // Исправлено: UserId и BookId вместо UserID и BookID
                var existingEntry = Core.DB.UserReadingLists
                    .FirstOrDefault(l => l.UserId == currentUserId && l.BookId == _currentBook.BookId);

                if (existingEntry != null)
                {
                    existingEntry.ListType = selectedType;
                    MessageBox.Show("Статус книги обновлен!");
                }
                else
                {
                    // Создаем новую запись с учетом корректных имен полей
                    UserReadingLists newListEntry = new UserReadingLists
                    {
                        UserId = currentUserId,       
                        BookId = _currentBook.BookId, 
                        ListType = selectedType,
                        AddedAt = DateTime.Now        
                    };

                    Core.DB.UserReadingLists.Add(newListEntry);
                    MessageBox.Show("Книга добавлена в ваш список!");
                }

                Core.DB.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
    }
}