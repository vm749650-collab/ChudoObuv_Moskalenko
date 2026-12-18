using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace ChudoObuv
{
    public class PhotoPathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string fileName = value as string;
            string basePath = @"C:\Users\User\Desktop\уч практика\Images\";
            if (string.IsNullOrWhiteSpace(fileName))
                return new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
            string fullPath = Path.Combine(basePath, fileName);
            if (File.Exists(fullPath))
                return new BitmapImage(new Uri(fullPath));

            return new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}