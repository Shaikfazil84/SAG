using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Halliburton.Visualization
{
    /// <summary>
    /// Interaction logic for HalUIContainer.xaml
    /// </summary>
    public partial class HalUIContainer : Window, INotifyPropertyChanged
    {
        private double _width, _height, _top, _left;
        private Selector _host;

        private UIElement _undockedItem;
        public UIElement UndockedItem { get { return _undockedItem; } }

        private bool _hideWhenClosed = false;
        public bool HideWhenClosed { set { _hideWhenClosed = value; } }

        private bool _enlarged = false;

        public Visibility CloseButtonVisibility { get { return _btClose.Visibility; } set { _btClose.Visibility = value; } }
        public Visibility MaxButtonVisibility { get { return _btMax.Visibility; } set { _btMax.Visibility = value; } }
        public Visibility MinButtonVisibility { get { return _btMin.Visibility; } set { _btMin.Visibility = value; } }
        public Visibility HeaderVisibility { get { return _headerGrid.Visibility; } set { _headerGrid.Visibility = value; } }
        public ContentControl HostedContent { get { return _container; } }

        protected override void OnStateChanged(EventArgs e)
        {
            if (WindowState == System.Windows.WindowState.Maximized && MaxButtonVisibility == System.Windows.Visibility.Collapsed)
            {
                WindowState = System.Windows.WindowState.Normal;
            }
        }

        public HalUIContainer(UIElement content, string title)
        {
            InitializeComponent();

            _header.Content = this.Title = title;
            _container.Content = content;
        }
        private LinearGradientBrush _ContainerBackground = new LinearGradientBrush();
        public LinearGradientBrush ContainerBackground
        {
            get { return _ContainerBackground; }
            set
            {
                _ContainerBackground = value;
                OnPropertyChanged("ContainerBackground");
            }
        }


        public HalUIContainer(Selector host, UIElement undockedItem, string title)
        {
            InitializeComponent();

            _host = host;
            _header.Content = this.Title = title;

        
            if (undockedItem is TabItem)
            {
                TabControl tabControl = new TabControl();
                tabControl.BorderThickness = new Thickness(0);
                tabControl.Background = new SolidColorBrush(Colors.Transparent);
                tabControl.Items.Add(undockedItem);
                _container.Content = tabControl;
            }
            else
            {
                _container.Content = undockedItem;      
            }
            _undockedItem = undockedItem;      
        }

        public void SetAutoCloseWhenOwnerIsClosed(Window owner)
        {
            owner.Closed += new EventHandler(owner_Closed);
        }
        public void RemoveEventAndCloseSelf()
        {
            this.Closing -= new System.ComponentModel.CancelEventHandler(Window_Closing);

            if (_container.Content is TabControl)
                (_container.Content as TabControl).Items.Clear();
            else
                _container.Content = null;

            this.Close();
        }

        internal void ForceClosing()
        {
            _hideWhenClosed = false;
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_hideWhenClosed)
            {
                e.Cancel = true;
                Visibility = Visibility.Collapsed;
                return;
            }
            if (_container.Content is TabControl)
                (_container.Content as TabControl).Items.Clear();
            else
                _container.Content = null;

            if (_host != null)
            {
                _host.Items.Add(_undockedItem);
                if (_host.Items.Count == 1)
                {
                    _host.SelectedItem = _undockedItem;
                }
            }
            this.Closing -= new System.ComponentModel.CancelEventHandler(Window_Closing);
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Closing += new System.ComponentModel.CancelEventHandler(Window_Closing);
        }
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F5)
                e.Handled = true;
        }
        private void owner_Closed(object sender, EventArgs e)
        {
            _hideWhenClosed = false;
            this.Close();
        }
        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (Mouse.LeftButton == MouseButtonState.Pressed)
                this.DragMove();
        }
        private void Button_CloseClick(object sender, RoutedEventArgs e)
        {         
            this.Close();
        }
        private void Button_MaxClick(object sender, RoutedEventArgs e)
        {      
            if (!_enlarged)
            {
                _enlarged = true;
                _header.MouseLeftButtonDown += new MouseButtonEventHandler(Header_MouseLeftButtonDown);
                this.ResizeMode = ResizeMode.CanResizeWithGrip;          
                Width = _width;
                Height = _height;
                Top = _top;
                Left = _left;
                this.Activate();
            }
            else
            {
                _enlarged = false;
                _header.MouseLeftButtonDown -= new MouseButtonEventHandler(Header_MouseLeftButtonDown);
                this.ResizeMode = ResizeMode.NoResize;      
                _width = Width;
                _height = Height;
                _top = Top;
                _left = Left;

                bool isInSecondaryMonitor = _left - SystemParameters.PrimaryScreenWidth > 0 && System.Windows.Forms.Screen.AllScreens.Length > 1;
                Top = 0;
                Left = isInSecondaryMonitor ? SystemParameters.PrimaryScreenWidth + 1 : 0;
                Width = isInSecondaryMonitor ? System.Windows.Forms.Screen.AllScreens[1].Bounds.Size.Width : SystemParameters.PrimaryScreenWidth;
                Height = isInSecondaryMonitor ? System.Windows.Forms.Screen.AllScreens[1].Bounds.Size.Height : SystemParameters.PrimaryScreenHeight - 30;
                this.Activate();
            }
        }
        private void Button_MinClick(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        private void Label_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (MaxButtonVisibility != System.Windows.Visibility.Collapsed)
            {
                Button_MaxClick(_btMax, null);
            }
        }

        #region INotifyPropertyChanged Members
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = this.PropertyChanged;
            if (handler != null)
            {
                PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
                handler(this, e);
            }
        }
        #endregion
    }
}
