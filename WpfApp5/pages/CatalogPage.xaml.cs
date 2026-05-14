using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp5.pages
{
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();
            // Обновляем данные (убедись, что имя LBoxBooks совпадает с XAML)
            LBoxBooks.ItemsSource = Core.DB.Books.ToList();
        }

        // Этот метод отсутствовал на скрине {B6E45A6F-03A7-4D8D-AAE1-694B6BC0343D}.png
        private void BtnDetails_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var selectedBook = btn.Tag as Books; // Получаем книгу из Tag кнопки

            if (selectedBook != null)
            {
                // Переход на страницу книги
                NavigationService.Navigate(new BookPage(selectedBook));
            }
        }
    }
}