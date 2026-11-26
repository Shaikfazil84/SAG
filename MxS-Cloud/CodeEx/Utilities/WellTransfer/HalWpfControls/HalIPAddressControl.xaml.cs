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
    /// Interaction logic for HalIPAddressControl.xaml
    /// </summary>
    public partial class HalIPAddressControl : UserControl
    {
        public const int IPMax = 255;
        public const int IPMin = 0;
        public const int IPLength = 4;
        private bool _isKeyDown = false;

        private bool _isValidIPAddress = true;
        public bool IsValidIPAddress
        {
            get { return _isValidIPAddress; }
            set { _isValidIPAddress = value; }
        }

        public static readonly DependencyProperty IPAddressBoxWidthProperty
        = DependencyProperty.Register("IPAddressBoxWidth", typeof(int), typeof(HalIPAddressControl), new FrameworkPropertyMetadata(150));

        public int IPAddressBoxWidth
        {
            get { return (int)GetValue(IPAddressBoxWidthProperty); }
            set { SetValue(IPAddressBoxWidthProperty, value); }
        }

        public static readonly DependencyProperty IPAddressProperty
        = DependencyProperty.Register("IPAddress", typeof(string), typeof(HalIPAddressControl), new FrameworkPropertyMetadata("", new PropertyChangedCallback(OnIPAddressContentChanged)));

        public string IPAddress
        {
            get { return (string)GetValue(IPAddressProperty); }
            set { SetValue(IPAddressProperty, value); }
        }

        private static void OnIPAddressContentChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            HalIPAddressControl halIPAddressControl = (HalIPAddressControl)sender;
            if (e.NewValue != null && e.NewValue != e.OldValue)
                halIPAddressControl.OnIPAddressContentChanged(e.OldValue, e.NewValue);
        }

        void OnIPAddressContentChanged(object oldValue, object newValue)
        {
            IsValidIPAddress = SetIPAddress(newValue.ToString());
        }

        public HalIPAddressControl()
        {
            InitializeComponent();
            this.LostFocus += new RoutedEventHandler(HalIPAddressControl_LostFocus);
        }

        private bool SetIPAddress(string ipAdress)
        {            
            string[] ipAdressArray = ipAdress.Split('.');

            if (ipAdressArray.Length < IPLength)
            {
                return false;
            }

            bool isValid = true;
            for (int i = 0; i < IPLength; i++)
            {             
                int ip = 0;
                if((isValid = CheckValidAddress(ipAdressArray[i], out ip)) == false)               
                    break;
            }
           
            if (!_isKeyDown)
            {
                tbIP1.Text = ipAdressArray[0];
                tbIP2.Text = ipAdressArray[1];
                tbIP3.Text = ipAdressArray[2];
                tbIP4.Text = ipAdressArray[3];
            }

            if (tbIP1.Text == "" && tbIP2.Text == "" && tbIP3.Text == "" && tbIP4.Text == "")
                isValid = true;      

            if (isValid)
                _errorImage.Visibility = Visibility.Collapsed;

            else
            {
                _errorImage.Visibility = Visibility.Visible;
                _errorImage.ToolTip = String.Format("Invalid IP Adress. Please enter number between {0} and {1} ", IPMin, IPMax);
            }

            _isKeyDown = false;
            return isValid;         
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            _isKeyDown = true;
            int IP = 0;
            try
            {
                TextBox tbIP = (TextBox)e.OriginalSource;
                // If the current TextBox.Text has invalid IP address, tab key is disabled 
                if (e.Key == Key.Tab && !CheckValidAddress(tbIP.Text, out IP))
                    e.Handled = true;

                // Move cursor to left control or delete by Backspace 
                if ((e.Key == Key.Back || e.Key == Key.Left) && tbIP.SelectionStart == 0 && tbIP.Name != "tbIP1")
                    tbIP.MoveFocus(new TraversalRequest(FocusNavigationDirection.Previous));


                // Move cursor to right control
                if (e.Key == Key.Right && tbIP.SelectionStart == 3 && tbIP.Name != "tbIP4")
                    tbIP.MoveFocus((new TraversalRequest(FocusNavigationDirection.Next)));

                // Delete by Delete key
                if (e.Key == Key.Delete && tbIP.SelectionStart == 0 && tbIP.Text == "" && tbIP.Name != "tbIP4")
                    tbIP.MoveFocus((new TraversalRequest(FocusNavigationDirection.Next)));
            }
            catch { };

        }

        protected override void OnPreviewTextInput(System.Windows.Input.TextCompositionEventArgs e)
        {            
            e.Handled = !e.Text.All(cc => Char.IsNumber(cc));          
        }

        private void tbIP_TextChanged(object sender, TextChangedEventArgs e)
        {           
            TextBox tbIP = (TextBox)sender;
          
            // if text is changed by keyboard, need to update IPAddress property
            if (_isKeyDown)
            {
                int IP= 0;
                string[] ipAddress = new string[] { tbIP1.Text, tbIP2.Text, tbIP3.Text, tbIP4.Text };
                IPAddress = string.Join(".", ipAddress);
                if (tbIP.Text != "")
                {
                    // If the current TextBox.Text has 3 digits and is valid, auto move cursor to next TextBox
                    if (tbIP.SelectionStart == 3 && tbIP.Name != "tbIP4" && CheckValidAddress(tbIP.Text, out IP))
                        tbIP.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                }
              
            }          
        }

        private bool CheckValidAddress(string IP, out int IPnum)
        {
            if (IP == "" && (tbIP1.IsKeyboardFocused || tbIP2.IsKeyboardFocused || tbIP3.IsKeyboardFocused || tbIP4.IsKeyboardFocused))
            {             
                IPnum = 0;
                return true;          
            }       

            if (Int32.TryParse(IP, out IPnum))
            {
                if (IPnum > IPMax || IPnum < IPMin)
                    return false;
            }

            else
                return false;
          
            return true;
        }

        private void UserControl_GotFocus(object sender, RoutedEventArgs e)
        {
            if(e.OriginalSource is HalIPAddressControl)
                tbIP1.Focus();
        }

        void HalIPAddressControl_LostFocus(object sender, RoutedEventArgs e)
        {
            string[] ipAddress;
            if (!tbIP1.IsKeyboardFocused && !tbIP2.IsKeyboardFocused && !tbIP3.IsKeyboardFocused && !tbIP4.IsKeyboardFocused)
            {
                ipAddress = new string[] { tbIP1.Text, tbIP2.Text, tbIP3.Text, tbIP4.Text };
                SetIPAddress(string.Join(".", ipAddress));
            }
        }
    }
}
