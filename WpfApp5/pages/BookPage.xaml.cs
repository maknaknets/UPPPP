using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp5.pages
{
    public partial class BookPage : Page
    {
        private Books _currentBook;

        public BookPage(Books book)
        {
            InitializeComponent();
            _currentBook = book;
            DataContext = _currentBook;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void BtnRead_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Открыта читалка для книги: {_currentBook.Title}", "Чтение", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void UpdateUserList(string listType)
        {
            try
            {
                int userId = Core.CurrentUser.UserId;
                int bookId = _currentBook.BookId;

                var existingEntry = Core.DB.UserReadingLists
                    .FirstOrDefault(x => x.UserId == userId && x.BookId == bookId);

                if (existingEntry != null)
                {
                    existingEntry.ListType = listType;
                    existingEntry.AddedAt = DateTime.Now;
                    MessageBox.Show($"Статус книги изменен на '{listType}'", "Обновление");
                }
                else
                {
                    var newItem = new UserReadingLists
                    {
                        UserId = userId,
                        BookId = bookId,
                        ListType = listType,
                        AddedAt = DateTime.Now
                    };
                    Core.DB.UserReadingLists.Add(newItem);
                    MessageBox.Show($"Книга добавлена в список '{listType}'", "Успех");
                }

                Core.DB.SaveChanges();
            }
            catch (Exception ex)
            {
                var message = ex.InnerException?.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Ошибка БД: {message}", "Ошибка");
            }
        }

        private void BtnAddToList_Click(object sender, RoutedEventArgs e)
        {
            UpdateUserList("Хочу прочитать");
        }

        private void BtnAddToReading_Click(object sender, RoutedEventArgs e)
        {
            UpdateUserList("Хочу прочитать");
            BtnAddToReading.IsEnabled = false;
            BtnAddToReading.Content = "В списке";
        }

        private void BtnMarkAsRead_Click(object sender, RoutedEventArgs e)
        {
            UpdateUserList("Прочитано");
            BtnMarkAsRead.IsEnabled = false;
            BtnAddToReading.IsEnabled = false;
        }

        private void BtnSendComplaint_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtComplaint.Text))
            {
                MessageBox.Show("Пожалуйста, введите текст жалобы.", "Внимание");
                return;
            }

            try
            {
                var complaint = new Complaints
                {
                    ComplainantId = Core.CurrentUser.UserId,
                    BookId = _currentBook.BookId,
                    ComplaintText = TxtComplaint.Text,
                    CreatedAt = DateTime.Now,
                    Status = "Pending",
                    Reason = "Жалоба от пользователя"
                };

                Core.DB.Complaints.Add(complaint);
                Core.DB.SaveChanges();

                MessageBox.Show("Жалоба успешно отправлена!", "Успех");
                TxtComplaint.Clear();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        MessageBox.Show($"Свойство: {validationError.PropertyName} Ошибка: {validationError.ErrorMessage}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критическая ошибка: {ex.Message}");
            }
        }
    }
}