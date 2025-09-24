using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace FoodOrderApp.Converters
{
    public class BoolToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isAvailable && targetType == typeof(Brush))
            {
                return isAvailable ? Brushes.Blue : Brushes.Red;
            }
            return Brushes.Gray; // Default if value is not a boolean
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}