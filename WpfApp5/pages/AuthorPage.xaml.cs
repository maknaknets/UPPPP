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

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text))
            {
                MessageBox.Show("Введите название книги");
                return;
            }


            MessageBox.Show("Книга успешно сохранена!");
        }
    }
}