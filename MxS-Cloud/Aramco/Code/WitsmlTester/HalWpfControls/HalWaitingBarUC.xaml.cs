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

namespace Halliburton.Visualization
{
    /// <summary>
    /// Interaction logic for HalWaitingBarUC.xaml
    /// </summary>
    public partial class HalWaitingBarUC : UserControl
    {
        public HalWaitingBarUC()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty LoadingMessageProperty
        = DependencyProperty.Register("LoadingMessage", typeof(string), typeof(HalWaitingBarUC), new FrameworkPropertyMetadata("waiting"));

        public string LoadingMessage
        {
            get { return (string)GetValue(LoadingMessageProperty); }
            set { SetValue(LoadingMessageProperty, value); }
        }
    }
}
