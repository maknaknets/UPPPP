using System.Linq;
using System.Windows.Controls;

namespace WpfApp5.pages
{
    public partial class ListsPage : Page
    {
        public ListsPage()
        {
            InitializeComponent();
            LoadUserLists();
        }

        private void LoadUserLists()
        {
            // Фильтруем списки только для текущего авторизованного пользователя
            var myBooks = Core.DB.UserReadingLists
                                 .Where(l => l.UserId == Core.CurrentUser.UserId)
                                 .ToList();

            DGridMyLists.ItemsSource = myBooks;
        }
    }
}