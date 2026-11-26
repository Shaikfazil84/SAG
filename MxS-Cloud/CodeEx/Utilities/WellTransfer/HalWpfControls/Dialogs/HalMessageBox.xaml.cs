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
using System.Windows.Shapes;

namespace Halliburton.Visualization.Dialogs
{
    /// <summary>
    /// Interaction logic for HalMessageBox.xaml
    /// </summary>
    public partial class HalMessageBox : SperryWindow
    {    
        static HalMessageBox _messageBox;
        static private double _messageBoxHeight;
        public HalMessageBox()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(HalMessageBox_Loaded);        
        }

        void HalMessageBox_Loaded(object sender, RoutedEventArgs e)
        {
            if (_messageBoxHeight != 0)
            {
                _messageBox.Height = _messageBoxHeight;
            }
            else
            {
                _messageBox.Height = grid.DesiredSize.Height + 50;
            }
            CenterOwner();
        }
     
        public static HalMessageBoxResult ResultMessage { get; set; }
        public  HalMessageBoxResult Result { get; set; }

        public static HalMessageBoxResult Show(string message)
        {
            return Show(string.Empty, message, HalMessageBoxButtons.OK, HalMessageBoxImage.Default, Visibility.Visible, null,0);
        }

        public static HalMessageBoxResult Show(string title, string message)
        {
            return Show(title, message, HalMessageBoxButtons.OK, HalMessageBoxImage.Default, Visibility.Visible, null,0);
        }

        public static HalMessageBoxResult Show(string title, string message, Visibility helpButtonVisibility)
        {
            return Show(title, message, HalMessageBoxButtons.OK, HalMessageBoxImage.Default, helpButtonVisibility, null,0);
        }

        public static HalMessageBoxResult Show(string title, string message, ImageSource iconTitle)
        {
            return Show(title, message, HalMessageBoxButtons.OK, HalMessageBoxImage.Default, Visibility.Visible, iconTitle,0);
        }

        public static HalMessageBoxResult Show(string title, string message, Visibility helpButtonVisibility, ImageSource iconTitle)
        {
            return Show(title, message, HalMessageBoxButtons.OK, HalMessageBoxImage.Default, helpButtonVisibility, iconTitle,0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxButtons buttonOption)
        {
            return Show(title, message, buttonOption, HalMessageBoxImage.Default, Visibility.Visible, null,0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxButtons buttonOption, Visibility helpButtonVisibility)
        {
            return Show(title, message, buttonOption, HalMessageBoxImage.Default, helpButtonVisibility, null, 0);
        }

        public static HalMessageBoxResult Show(string title, string message,  HalMessageBoxButtons buttonOption, ImageSource iconTitle)
        {
            return Show(title, message, buttonOption, HalMessageBoxImage.Default,  Visibility.Visible, iconTitle, 0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxButtons buttonOption, Visibility helpButtonVisibility, ImageSource iconTitle)
        {
            return Show(title, message, buttonOption, HalMessageBoxImage.Default, helpButtonVisibility, iconTitle, 0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxImage image)
        {
            return Show(title, message, HalMessageBoxButtons.OK, image, Visibility.Visible, null, 0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxImage image, Visibility helpButtonVisibility)
        {
            return Show(title, message, HalMessageBoxButtons.OK, image, helpButtonVisibility, null, 0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxImage image, ImageSource iconTitle)
        {
            return Show(title, message, HalMessageBoxButtons.OK, image, Visibility.Visible, iconTitle, 0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxImage image, Visibility helpButtonVisibility, ImageSource iconTitle)
        {
            return Show(title, message, HalMessageBoxButtons.OK, image, helpButtonVisibility, iconTitle, 0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxButtons buttonOption, HalMessageBoxImage image)
        {
            return Show(title, message, buttonOption, image, Visibility.Visible, null, 0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxButtons buttonOption, HalMessageBoxImage image, Visibility helpButtonVisibility)
        {
            return Show(title, message, buttonOption, image, helpButtonVisibility, null, 0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxButtons buttonOption, HalMessageBoxImage image, ImageSource iconTitle)
        {
            return Show(title, message, buttonOption, image, Visibility.Visible, iconTitle, 0);
        }

        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxButtons buttonOption, HalMessageBoxImage image, Visibility helpButtonVisibility, ImageSource iconTitle)
        {
            return Show(title, message, buttonOption, image, helpButtonVisibility, iconTitle, 0);
        }
        
        public static HalMessageBoxResult Show(string title, string message, HalMessageBoxButtons buttonOptions, HalMessageBoxImage image, Visibility helpButtonVisibility, ImageSource titleIcon,double height)
        {
            _messageBox = new HalMessageBox();
           
            HalMessageBoxViewModel _viewModel = new HalMessageBoxViewModel(_messageBox, title, message, buttonOptions, image, height,helpButtonVisibility,titleIcon);          
            _messageBox.DataContext = _viewModel;
            _messageBoxHeight = height;
            if ((Application.Current != null)&& (Application.Current.MainWindow.IsActive == true))
            {
                _messageBox.Owner = Application.Current.MainWindow;
            }
            _messageBox.ShowDialog();
            _messageBox.Result = ResultMessage;
            return _messageBox.Result;
        }

        private void CenterOwner() 
        {
            // MLA - 10/10/2011 - We cannot use the '_messageBox.WindowStartupLocation = WindowStartupLocation.CenterOwner;' call where we earlier assigned '_messageBox.Owner = Application.Current.MainWindow;'.
            // We have to use this made method called at the end of the 'Loaded' method since the initial measurement would be off due to being built using a 'DataContext' that is only set on the 'Loaded' event.
            // If we didn't do it this way, the message dialog shows up above the parent window due to incorrect measurements.
            // For more info - http://stackoverflow.com/questions/1739490/wpf-center-child-window-not-working-with-sizetocontent/1745319
            if (Owner != null) 
            { 
                double top = Owner.Top + ((Owner.Height - this.ActualHeight) / 2); 
                double left = Owner.Left + ((Owner.Width - this.ActualWidth) / 2); 
                this.Top = top < 0 ? 0 : top; this.Left = left < 0 ? 0 : left; 
            } 
        }

       
    }
}
