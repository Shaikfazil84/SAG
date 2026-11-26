using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Globalization;


namespace Halliburton.Visualization
{
    /// <summary>
    /// Interaction logic for HalProgressBarUC.xaml
    /// </summary>
    public partial class HalProgressBarUC : UserControl
    {

        public static readonly DependencyProperty ProgressBarHeightProperty
        = DependencyProperty.Register("ProgressBarHeight", typeof(int), typeof(HalProgressBarUC), new FrameworkPropertyMetadata(15));

        public int ProgressBarHeight
        {
            get { return (int)GetValue(ProgressBarHeightProperty); }
            set { SetValue(ProgressBarHeightProperty, value); }
        }

        public static readonly DependencyProperty ProgressBarWidthProperty
        = DependencyProperty.Register("ProgressBarWidth", typeof(int), typeof(HalProgressBarUC), new FrameworkPropertyMetadata(100));

        public int ProgressBarWidth
        {
            get { return (int)GetValue(ProgressBarWidthProperty); }
            set { SetValue(ProgressBarWidthProperty, value); }
        }

        public static readonly DependencyProperty ProgressBarValueProperty
        = DependencyProperty.Register("ProgressBarValue", typeof(int), typeof(HalProgressBarUC));

        public int ProgressBarValue
        {
            get { return (int)GetValue(ProgressBarValueProperty); }
            set { SetValue(ProgressBarValueProperty, value); }
        }

        public static readonly DependencyProperty ProgressBarMaximumProperty
       = DependencyProperty.Register("ProgressBarMaximum", typeof(int), typeof(HalProgressBarUC), new FrameworkPropertyMetadata(100));

        public int ProgressBarMaximum
        {
            get { return (int)GetValue(ProgressBarMaximumProperty); }
            set { SetValue(ProgressBarMaximumProperty, value); }
        }

        public static readonly DependencyProperty DisplayValueProperty
        = DependencyProperty.Register("DisplayValue", typeof(string), typeof(HalProgressBarUC), new FrameworkPropertyMetadata(""));

        public string DisplayValue
        {
            get { return (string)GetValue(DisplayValueProperty); }
            set { SetValue(DisplayValueProperty, value); }
        }

        public static readonly DependencyProperty TextLocationProperty
      = DependencyProperty.Register("TextLocation", typeof(Location), typeof(HalProgressBarUC), new FrameworkPropertyMetadata(Location.Left));

        public Location TextLocation
        {
            get { return (Location)GetValue(TextLocationProperty); }
            set { SetValue(TextLocationProperty, value); }
        }

        public HalProgressBarUC()
        {
            InitializeComponent();
        }
       
    }

    public enum Location
    {
        Left,
        Center,
        Right       
    }

    public class EnumToIntConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            return System.Convert.ToInt32(value);
        }

        public object ConvertBack(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            return (Location)value;
        }
    }

}
