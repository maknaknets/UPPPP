using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp5.pages
{
    public partial class AuthorPage : Page
    {
        public AuthorPage()
        {
            InitializeComponent();
        }

        private void BtnAddBook_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text) || string.IsNullOrWhiteSpace(TxtDescription.Text))
            {
                MessageBox.Show("Заполните название и описание книги.", "Ошибка");
                return;
            }

            try
            {
                // Создаем новый объект книги
                var newBook = new Books
                {
                    Title = TxtTitle.Text.Trim(),
                    Description = TxtDescription.Text.Trim(),
                    CoverPath = string.IsNullOrWhiteSpace(TxtCoverPath.Text) ? "default.jpg" : TxtCoverPath.Text.Trim(),
                    AuthorId = Core.CurrentUser.UserId, // Привязываем к текущему автору
                    CreatedAt = DateTime.Now
                };

                Core.DB.Books.Add(newBook);
                Core.DB.SaveChanges();

                MessageBox.Show("Книга успешно добавлена в каталог!", "Успех");

                // Очищаем поля после успешного добавления
                TxtTitle.Clear();
                TxtDescription.Clear();
                TxtCoverPath.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при сохранении: {ex.Message}", "Ошибка БД");
            }
        }
    }
}