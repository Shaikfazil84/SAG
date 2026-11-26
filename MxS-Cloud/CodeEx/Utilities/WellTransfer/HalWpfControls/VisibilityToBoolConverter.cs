using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Halliburton.Visualization
{
    public sealed class VisibilityToBoolConverter : IValueConverter
    {
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null && value is Visibility && (Visibility)value == Visibility.Visible)
            {
                return true;
            }
            return false;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
