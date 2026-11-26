using Halliburton.Visualization;
using Sperry.Witsml.Tester.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sperry.Witsml.Tester
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : SperryWindow
    {
        public MainWindow()
        {
            DataContext = new MainWindowViewModel();
            InitializeComponent();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                var viewModel = DataContext as MainWindowViewModel;
                if (viewModel != null)
                {
                    viewModel.WitsmlPassword = passwordBox.Password;
                }
            }
        }

        private void PasswordBox_PasswordChanged1(object sender, RoutedEventArgs e)
        {
            var passwordBox = sender as PasswordBox;
            if (passwordBox != null)
            {
                var viewModel = DataContext as MainWindowViewModel;
                if (viewModel != null)
                {
                    viewModel.ProxyPassword = passwordBox.Password;
                }
            }
        }

        private void HideDockPanel_Click(object sender, RoutedEventArgs e)
        {
            if (AdvancedSettings.Visibility == Visibility.Visible)
            {
                AdvancedSettings.Visibility = Visibility.Collapsed;
            }
            else
            {
                AdvancedSettings.Visibility = Visibility.Visible;
            }
        }

    }
}
