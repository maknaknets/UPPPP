using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp5.pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            RefreshAll();
        }

        private void RefreshAll()
        {
            LBoxComplaints.ItemsSource = Core.DB.Complaints.ToList();
            LBoxUnfreezeRequests.ItemsSource = Core.DB.UnfreezeRequests.ToList();
            LBoxAuthorRequests.ItemsSource = Core.DB.AuthorRequests.ToList();

            LBoxFrozenBooks.ItemsSource = Core.DB.Books.Where(b => b.IsFrozen == true).ToList();
            LBoxFrozenUsers.ItemsSource = Core.DB.Users.Where(u => u.IsFrozen == true).ToList();

            // Отзывы фильтруем по замороженным книгам или пользователям, 
            // так как в таблице Reviews нет своего поля IsFrozen
            LBoxFrozenReviews.ItemsSource = Core.DB.Reviews
                .Where(r => r.Books.IsFrozen == true || r.Users.IsFrozen == true).ToList();
        }

        // --- ОБРАБОТЧИКИ ДЛЯ ЖАЛОБ ---

        private void BtnAcceptComplaint_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button).CommandParameter is Complaints comp)
            {
                var book = Core.DB.Books.FirstOrDefault(b => b.BookId == comp.BookId);
                if (book != null) book.IsFrozen = true;

                Core.DB.Complaints.Remove(comp);
                Core.DB.SaveChanges();
                RefreshAll();
            }
        }

        private void BtnDeleteComplaint_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button).CommandParameter is Complaints comp)
            {
                Core.DB.Complaints.Remove(comp);
                Core.DB.SaveChanges();
                RefreshAll();
            }
        }

        // --- ОБРАБОТЧИКИ ДЛЯ РАЗМОРОЗКИ (Исправляют ошибки со скриншота) ---

        private void BtnAcceptUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button).CommandParameter is UnfreezeRequests req)
            {
                var user = Core.DB.Users.FirstOrDefault(u => u.UserId == req.UserId);
                if (user != null) user.IsFrozen = false;

                Core.DB.UnfreezeRequests.Remove(req);
                Core.DB.SaveChanges();
                RefreshAll();
            }
        }

        private void BtnRejectUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button).CommandParameter is UnfreezeRequests req)
            {
                Core.DB.UnfreezeRequests.Remove(req);
                Core.DB.SaveChanges();
                RefreshAll();
            }
        }

        // --- ОБРАБОТЧИКИ ДЛЯ АВТОРСТВА (Исправляют ошибки со скриншота) ---

        private void BtnAcceptAuthor_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button).CommandParameter is AuthorRequests req)
            {
                var user = Core.DB.Users.FirstOrDefault(u => u.UserId == req.UserId);
                if (user != null) user.RoleId = 2; // Предположим, 2 - это ID автора

                Core.DB.AuthorRequests.Remove(req);
                Core.DB.SaveChanges();
                RefreshAll();
            }
        }

        private void BtnRejectAuthor_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button).CommandParameter is AuthorRequests req)
            {
                Core.DB.AuthorRequests.Remove(req);
                Core.DB.SaveChanges();
                RefreshAll();
            }
        }
    }
}