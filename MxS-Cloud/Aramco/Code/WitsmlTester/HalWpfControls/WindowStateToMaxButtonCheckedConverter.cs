using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace Halliburton.Visualization
{
    public sealed class WindowStateToMaxButtonCheckedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            bool isChecked = false;
            WindowState currentState = (WindowState)value;
            if (currentState == WindowState.Maximized)
            {
                isChecked = true;
            }
            return isChecked;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
