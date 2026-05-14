using System;
using System.Windows;
using WpfApp5.models;

namespace WpfApp5.data
{
    public static class DbHelper
    {
        public static bool SaveChanges()
        {
            try
            {
                Core.DB.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}