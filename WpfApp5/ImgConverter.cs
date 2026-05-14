using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

public class ImgConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        try
        {
            // Собираем полный путь к ресурсу
            string path = value as string;
            if (string.IsNullOrEmpty(path)) return null;

            // Если путь в БД без слеша в начале, добавляем его
            if (!path.StartsWith("/")) path = "/" + path;

            return new BitmapImage(new Uri($"pack://application:,,,{path}", UriKind.Absolute));
        }
        catch
        {
            return null; // Или путь к картинке-заглушке "no_image.png"
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}