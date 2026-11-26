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
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace Halliburton.Visualization
{
    /// <summary>
    /// Interaction logic for HalBusyIndicatorUC.xaml
    /// </summary>
    public partial class HalBusyIndicator : UserControl
    {
        public HalBusyIndicator()
        {
            InitializeComponent();
        }


        public bool IsBusy
        {
            get
            {
                return (bool)GetValue(IsBusyProperty);
            }
            set
            {
                SetValue(IsBusyProperty, value);
            }
        }
        public static DependencyProperty IsBusyProperty = DependencyProperty.Register("IsBusy", typeof(bool), typeof(HalBusyIndicator));

        public string BusyMessage
        {
            get
            {
                return (string)GetValue(BusyMessageProperty);
            }
            set
            {
                SetValue(BusyMessageProperty, value);
            }
        }
        public static DependencyProperty BusyMessageProperty = DependencyProperty.Register("BusyMessage", typeof(string), typeof(HalBusyIndicator));

        public ObservableCollection<BusyButtonProperties> ButtonProperties
        {
            get
            {
                return (ObservableCollection<BusyButtonProperties>)GetValue(ButtonPropertiesProperty);
            }
            set
            {
                SetValue(ButtonPropertiesProperty, value);
            }
        }
        public static DependencyProperty ButtonPropertiesProperty = DependencyProperty.Register("ButtonProperties", typeof(ObservableCollection<BusyButtonProperties>), typeof(HalBusyIndicator));

        private void BusyButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button)
            {
                if (((Button)sender).Tag != null)
                {
                    Action action = (Action)((Button)sender).Tag;
                    action();
                }
            }
        }
            
    }

    public class BusyButtonProperties : INotifyPropertyChanged
    {

        private string _name = "";
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
                NotifyPropertyChanged("Name");
            }
        }

        private Action _buttonAction = null;
        public Action ButtonAction
        {
            get
            {
                return _buttonAction;
            }
            set
            {
                _buttonAction = value;
                NotifyPropertyChanged("ButtonAction");
            }
        }

        private double _width = 75;
        public double Width
        {
            get
            {
                return _width;
            }
            set
            {
                _width = value;
                NotifyPropertyChanged("Width");
            }
        }

        #region INotifyPropertyChanged Members
        public event PropertyChangedEventHandler PropertyChanged;
        void NotifyPropertyChanged(string info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }

        }
        #endregion
    }
}
