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
            LoadComplaints();
        }

        private void LoadComplaints()
        {
            DGridComplaints.ItemsSource = Core.DB.Complaints.ToList();
        }

        private void BtnResolve_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, выбрана ли жалоба в таблице
            if (DGridComplaints.SelectedItem is Complaints selectedComplaint)
            {
                selectedComplaint.Status = "Resolved"; // Меняем статус
                Core.DB.SaveChanges();                 // Сохраняем в БД

                MessageBox.Show("Жалоба отмечена как решенная.", "Успех");
                LoadComplaints(); // Обновляем таблицу
            }
            else
            {
                MessageBox.Show("Выберите жалобу из списка.", "Внимание");
            }
        }
    }
}