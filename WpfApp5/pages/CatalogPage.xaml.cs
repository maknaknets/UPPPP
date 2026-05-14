using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace WpfApp5.pages
{
    public partial class CatalogPage : Page
    {
        public CatalogPage()
        {
            InitializeComponent();

            // Загрузка жанров (Используем GenreId и GenreName согласно схеме БД)
            var genres = Core.DB.Genres.ToList();
            // Исправлено: GenreID -> GenreId
            genres.Insert(0, new Genres { GenreId = 0, GenreName = "Все жанры" });
            ComboGenre.ItemsSource = genres;
            ComboGenre.SelectedIndex = 0;

            UpdateData();
        }

        private void UpdateData(object sender = null, EventArgs e = null)
        {
            if (LBoxBooks == null) return;

            var currentBooks = Core.DB.Books.ToList();

            // 1. Поиск
            if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
            {
                currentBooks = currentBooks.Where(b => b.Title.ToLower().Contains(TxtSearch.Text.ToLower())).ToList();
            }

            // 2. Фильтрация через навигационное свойство
            if (ComboGenre.SelectedIndex > 0)
            {
                var selectedGenre = ComboGenre.SelectedItem as Genres;

                // Вместо поиска через Core.DB.BookGenres, спрашиваем у самой книги, 
                // есть ли у неё в списке жанров тот, который мы выбрали.
                currentBooks = currentBooks
                    .Where(b => b.Genres.Any(g => g.GenreId == selectedGenre.GenreId))
                    .ToList();
            }

            // 3. Сортировка
            if (ComboSort.SelectedIndex == 1)
                currentBooks = currentBooks.OrderBy(b => b.Title).ToList();
            else if (ComboSort.SelectedIndex == 2)
                currentBooks = currentBooks.OrderByDescending(b => b.Title).ToList();

            LBoxBooks.ItemsSource = currentBooks;
        }

        private void BtnDetails_Click(object sender, RoutedEventArgs e)
        {
            // Убедитесь, что класс модели называется Books (согласно вашей схеме)
            if ((sender as Button).Tag is Books selectedBook)
            {
                NavigationService.Navigate(new BookPage(selectedBook));
            }
        }
    }
}