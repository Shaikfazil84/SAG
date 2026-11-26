using System;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Windows.Threading;
using System.Windows.Shapes;
using System.Windows.Input;
using System.ComponentModel;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Halliburton.Visualization.Dialogs;
using Halliburton.Visualization;
using WinInterop=System.Windows.Interop;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Windows.Interop; //For RegKey
using System.Windows.Data;

namespace Halliburton.Visualization
{
    public class HalWindow:Window
    {
        private Control _customFrame;
        private Point _ptCursorOffset;
        private MenuItem _restoreMenuItem;
        private MenuItem _maximizeMenuItem;
        private MenuItem _closeMenuItem;
        private MenuItem _minimizeMenuItem;
        private static double m_nMinHeight = 0;
        private static double m_nMinWidth = 0;

        private static readonly string SKIN_REGISTRY_KEY = "HalWpfControlsSkin";

        private static string SKIN_REGISTRY_PATH
        {
            get
            {
                return SperryUtils.ProductRegistryBasePath + "\\HalWpfControlsSkin";
            }
        }

        public static class SkinNames
        {
            public const string Sunshine = "Sunshine";
            public const string Midnight = "Midnight";
        }
        
      //  public static readonly DependencyProperty TittleBarProperty
      //= DependencyProperty.Register("TitleBar", typeof(Visibility), typeof(HalWindow), new FrameworkPropertyMetadata(Visibility.Visible));

      //  public Visibility TitleBar
      //  {
      //      get { return (Visibility)GetValue(TittleBarProperty); }
      //      set { SetValue(TittleBarProperty, value); }
      //  }

        public static readonly DependencyProperty HelpButtonProperty
        = DependencyProperty.Register("HelpButton", typeof(Visibility), typeof(HalWindow), new FrameworkPropertyMetadata(Visibility.Visible));

        public Visibility HelpButton
        {
            get { return (Visibility)GetValue(HelpButtonProperty); }
            set { SetValue(HelpButtonProperty, value); }
        }

        public static readonly DependencyProperty MinButtonProperty
        = DependencyProperty.Register("MinButton", typeof(Visibility), typeof(HalWindow), new FrameworkPropertyMetadata(Visibility.Visible));

        public Visibility MinButton
        {
            get { return (Visibility)GetValue(MinButtonProperty); }
            set { SetValue(MinButtonProperty, value); }
        }

        public static readonly DependencyProperty MaxButtonProperty
        = DependencyProperty.Register("MaxButton", typeof(Visibility), typeof(HalWindow), new FrameworkPropertyMetadata(Visibility.Visible));

        public Visibility MaxButton
        {
            get { return (Visibility)GetValue(MaxButtonProperty); }
            set { SetValue(MaxButtonProperty, value); }
        }

        public static readonly DependencyProperty CloseButtonProperty
        = DependencyProperty.Register("CloseButton", typeof(Visibility), typeof(HalWindow), new FrameworkPropertyMetadata(Visibility.Visible));

        public Visibility CloseButton
        {
            get { return (Visibility)GetValue(CloseButtonProperty); }
            set { SetValue(CloseButtonProperty, value); }
        }

        public static readonly DependencyProperty HalImageProperty
        = DependencyProperty.Register("HalImage", typeof(Visibility), typeof(HalWindow), new FrameworkPropertyMetadata(Visibility.Visible));

        public Visibility HalImage
        {
            get { return (Visibility)GetValue(HalImageProperty); }
            set { SetValue(HalImageProperty, value); }
        }

        public static readonly DependencyProperty HalImageSourceProperty
        = DependencyProperty.Register("HalImageSource", typeof(ImageSource), typeof(HalWindow), new FrameworkPropertyMetadata(null));

        public ImageSource HalImageSource
        {
            get { return (ImageSource)GetValue(HalImageSourceProperty); }
            set { SetValue(HalImageSourceProperty, value); }
        }

        private static  string _skinOption = "";
        public static string SkinOption
        {
            get { return _skinOption; }
            set 
            {
                if (_skinOption != value)
                {
                    _skinOption = value;
                    HalWindow_SkinChangedUpdated(_skinOption);
                }
            }
        }
    
        private FrameworkElement _sizingBorderLeft;
        private FrameworkElement _sizingBorderTopLeft;
        private FrameworkElement _sizingBorderTop;
        private FrameworkElement _sizingBorderTopRight;
        private FrameworkElement _sizingBorderRight;
        private FrameworkElement _sizingBorderBottomRight;
        private FrameworkElement _sizingBorderBottom;
        private FrameworkElement _sizingBorderBottomLeft;

        //public delegate void SkinChangedHandler(string skin);
        //public event SkinChangedHandler SkinChangedUpdated;
        //public void OnSkinChanged(string skin)
        //{
        //    if (SkinChangedUpdated != null)
        //        SkinChangedUpdated(skin);
        //}

        public delegate void HelpCommandHandler();
        public event HelpCommandHandler HelpCommandUpdated;
        public void OnHelpCommand()
        {
            if (HelpCommandUpdated != null)
                HelpCommandUpdated();
        }

        public HalWindow()
        {
            //if(i++ == 0)
              //  DefaultStyleKeyProperty.OverrideMetadata(typeof(HalWindow), new FrameworkPropertyMetadata(typeof(HalWindow)));   
            string source = "/Sperry.RTS.DataWriter.HalWpfControls;component/Images/Hal_red_trans.png";
            HalImageSource = new BitmapImage(SperryUtils.ConstructUri(source,UriKind.RelativeOrAbsolute));
          
            HelpCommandUpdated+=new HelpCommandHandler(HalWindow_HelpCommandUpdated);
       
            //SkinChangedUpdated += new SkinChangedHandler(HalWindow_SkinChangedUpdated);
            PropertyMetadata propertyMetadata = DefaultStyleKeyProperty.GetMetadata(typeof(HalWindow));
            if ((propertyMetadata == null) || propertyMetadata.DefaultValue.ToString() != "Halliburton.Visualization.HalWindow" )// || 
            {
                if (propertyMetadata.DefaultValue.GetType() != typeof(HalWindow))
                {
                    DefaultStyleKeyProperty.OverrideMetadata(typeof(HalWindow),
                                                                new FrameworkPropertyMetadata(typeof(HalWindow)));
                }   
            }
        
            this.SourceInitialized += new EventHandler(win_SourceInitialized);
            SkinOption = GetRegistrySkin();

            //if (RegistryMonitor.Thread == null)
            //{
            //    RegistryKey regKey = Registry.LocalMachine.OpenSubKey(SKIN_REGISTRY_PATH, true);
            //    if (regKey != null)
            //    {
            //        RegistryMonitor monitor = new RegistryMonitor(regKey);
            //        monitor.RegChanged += new EventHandler(monitor_RegChanged);
            //        monitor.Start();
            //    }
            //}
            m_nMinHeight = MinHeight;
            m_nMinWidth = MinWidth;
        }
     
        void monitor_RegChanged(object sender, EventArgs e)
        {
            SkinOption = GetRegistrySkin();
        }

       static void HalWindow_SkinChangedUpdated(string skin)
        {
            if (skin.Trim() != "")
            {
                if (skin.EndsWith(".xaml"))
                    SetSkin(Application.LoadComponent(SperryUtils.ConstructUri(@"/Sperry.RTS.DataWriter.HalWpfControls;component/Skins/" + skin, UriKind.Relative)) as ResourceDictionary);
                else
                    SetSkin(Application.LoadComponent(SperryUtils.ConstructUri(@"/Sperry.RTS.DataWriter.HalWpfControls;component/Skins/" + skin+".xaml", UriKind.Relative)) as ResourceDictionary);
            }
        }

        private static void SetSkin(ResourceDictionary skin)
        {
            try
            {      
                ResourceDictionary appSkin = Application.LoadComponent(SperryUtils.ConstructUri(@"/Sperry.RTS.DataWriter.HalWpfControls;component/ApplicationResources/ControlsStyle.xaml", UriKind.Relative)) as ResourceDictionary;
                ResourceDictionary generic = Application.LoadComponent(SperryUtils.ConstructUri(@"/Sperry.RTS.DataWriter.HalWpfControls;component/Themes/generic.xaml", UriKind.Relative)) as ResourceDictionary;   
                //Ideally, all MergedDictionaries should be cleared before changing style. 
                //Application.Current.Resources.MergedDictionaries.Clear();
                if (appSkin != null && generic != null)
                {
                    Application.Current.Resources.MergedDictionaries.Add(appSkin);
                    for (int i = 0; i < generic.MergedDictionaries.Count; i++)
                    {
                        string newSkin = generic.MergedDictionaries[i].Source.ToString();
                        ResourceDictionary control = new ResourceDictionary();
                        control = Application.LoadComponent(SperryUtils.ConstructUri(newSkin, UriKind.Relative)) as ResourceDictionary;
                        control.MergedDictionaries.Add(skin);
                        Application.Current.Resources.MergedDictionaries.Add(control);
                    }
                }
            }
            catch (Exception e)
            {
            }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            //  Handle TitleBar button commands (min/restore/close)
            CommandBindings.Add(new CommandBinding(HalWindowCommands.MinimizeWindow, OnCommand));
            CommandBindings.Add(new CommandBinding(HalWindowCommands.MaximizeWindow, OnCommand));
            CommandBindings.Add(new CommandBinding(HalWindowCommands.OKHalMessageBox, OnCommand));
            CommandBindings.Add(new CommandBinding(HalWindowCommands.YesHalMessageBox, OnCommand));
            CommandBindings.Add(new CommandBinding(HalWindowCommands.NoHalMessageBox, OnCommand));
            CommandBindings.Add(new CommandBinding(HalWindowCommands.CancelHalMessageBox, OnCommand));
            CommandBindings.Add(new CommandBinding(HalWindowCommands.CloseHalMessageBox, OnCommand));
            CommandBindings.Add(new CommandBinding(ApplicationCommands.Close, OnCommand));
            CommandBindings.Add(new CommandBinding(ApplicationCommands.Help, OnCommand));

            _customFrame = (Control)Template.FindName("PART_CustomFrame", this);
            if (_customFrame != null)
                UpdateFrameSettings();
        }

        private void UpdateFrameSettings()
        {
            Style style = (Style)TryFindResource(new ComponentResourceKey(typeof(HalWindow), "HalWindowStyle"));
            _customFrame.Style = style;
         
            // Make ASYNCHRONOUS call to method that can react to new style
            // (new settings are NOT detected when you call the method directly) 
            new Thread(() => { UpdateFrameBehavior(); }).Start();
        }

        private void UpdateFrameBehavior()
        {
            // Attach handlers to events in updated template (CaptionBar dragging, sizing borders...)
            // (because we were called from a different thread, we must also marshall back to the UI thread)
            Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, (ThreadStart)delegate
            {           
                FrameworkElement titleBar = (FrameworkElement)_customFrame.Template.FindName("PART_TitleBar", _customFrame);
                //FrameworkElement clientArea = (FrameworkElement)_customFrame.Template.FindName("ClientArea", _customFrame);
                //if (clientArea != null)
                //{
                //    ContextMenu skinSelection = (ContextMenu)titleBar.FindName("_skinSelection");
                //    foreach (MenuItem mi in skinSelection.Items)
                //    {
                //        if (SkinOption == mi.Header.ToString())
                //            mi.IsChecked = true;
                //        else
                //            mi.IsChecked = false;
                //    }

                //}
                if (titleBar != null)
                {
                    ContextMenu titleCommand = (ContextMenu)titleBar.FindName("_titleCommand");
                    _restoreMenuItem = (MenuItem)titleBar.FindName("_restore");
                    _maximizeMenuItem= (MenuItem)titleBar.FindName("_maximize");
                    _minimizeMenuItem = (MenuItem)titleBar.FindName("_minimize");
                    _closeMenuItem = (MenuItem)titleBar.FindName("_close");
                    _restoreMenuItem.IsEnabled = false;
                    _maximizeMenuItem.IsEnabled = true;

                    // Check if window enables context menu functionality
                    _closeMenuItem.SetBinding(MenuItem.IsEnabledProperty, new Binding("CloseButton") { Source = this, Converter = new VisibilityToBoolConverter() });
                    _minimizeMenuItem.SetBinding(MenuItem.IsEnabledProperty, new Binding("MinButton") { Source = this, Converter = new VisibilityToBoolConverter() });
                    _maximizeMenuItem.SetBinding(MenuItem.IsEnabledProperty, new Binding("MaxButton") { Source = this, Converter = new VisibilityToBoolConverter() });
                    
                    _maximizeMenuItem.Click += new RoutedEventHandler(titleCommandMenuItem_Click);
                    _restoreMenuItem.Click += new RoutedEventHandler(titleCommandMenuItem_Click);
                    _closeMenuItem.Click += new RoutedEventHandler(titleCommandMenuItem_Click);
                    _minimizeMenuItem.Click += new RoutedEventHandler(titleCommandMenuItem_Click);
                              
                    TitleBarVisibility titleBarVisibility = (TitleBarVisibility)titleBar.FindName("TitleBarVisibility");
                    if (this.Width < 400)
                    {
                        HalImage = Visibility.Hidden;
                    }
                                   
                    Image icon = (Image)titleBar.FindName("_icon");
                    icon.MouseLeftButtonDown += (sender, args) =>
                    {                      
                            args.Handled = true;
                            ContextMenu contextMenu = titleCommand;
                            contextMenu.PlacementTarget = icon;
                            contextMenu.IsOpen = true;
                        
                            if(args.ClickCount == 2)
                            Close();
                    };

                    // Support window dragging and double click via caption bar...
                    titleBar.MouseLeftButtonDown += (sender, args) =>
                    {
                        if (args.ClickCount == 2)
                        {
                            if (this.ResizeMode != ResizeMode.NoResize && MaxButton == Visibility.Visible)
                            {
                                if (this.WindowState == WindowState.Normal)
                                {
                                    _restoreMenuItem.IsEnabled = true;
                                    _maximizeMenuItem.IsEnabled = false;
                                    this.WindowState = WindowState.Maximized;
                                }
                                else if (WindowState == WindowState.Maximized)
                                {
                                    _restoreMenuItem.IsEnabled = false;
                                    _maximizeMenuItem.IsEnabled = true;
                                    this.WindowState = WindowState.Normal;
                                }
                            }
                        }
                        if (args.ButtonState != MouseButtonState.Released)
                            DragMove();
                    };

                }

                if (this.ResizeMode != ResizeMode.NoResize)
                {
                    _sizingBorderLeft = GetSizableBorder("PART_ResizeBorderLeft");
                    _sizingBorderTopLeft = GetSizableBorder("PART_ResizeBorderTopLeft");
                    _sizingBorderTop = GetSizableBorder("PART_ResizeBorderTop");
                    _sizingBorderTopRight = GetSizableBorder("PART_ResizeBorderTopRight");
                    _sizingBorderRight = GetSizableBorder("PART_ResizeBorderRight");
                    _sizingBorderBottomRight = GetSizableBorder("PART_ResizeBorderBottomRight");
                    _sizingBorderBottom = GetSizableBorder("PART_ResizeBorderBottom");
                    _sizingBorderBottomLeft = GetSizableBorder("PART_ResizeBorderBottomLeft");
                }
            });
        }

        void titleCommandMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem selectedMenuItem = e.OriginalSource as MenuItem;
            string selectedCommand = selectedMenuItem.Header as string;
            if (selectedCommand == "Maximize")
            {
                _restoreMenuItem.IsEnabled = true;
                _maximizeMenuItem.IsEnabled = false;
                this.WindowState = WindowState.Maximized;
            }
            else if (selectedCommand == "Restore")
            {
                _restoreMenuItem.IsEnabled = false;
                _maximizeMenuItem.IsEnabled = true;
                this.WindowState = WindowState.Normal;
            }
            else if (selectedCommand == "Minimize")
            {
                WindowState = WindowState.Minimized;
            }
            else
            {
                Close();
            }

        }

        private void OnCommand(object sender, ExecutedRoutedEventArgs args)
        {        
            if (args.Command == HalWindowCommands.MinimizeWindow)
                WindowState = WindowState.Minimized;

            else if (args.Command == HalWindowCommands.MaximizeWindow)
            {
                if (WindowState == WindowState.Maximized)
                {
                    _restoreMenuItem.IsEnabled = false;
                    _maximizeMenuItem.IsEnabled = true;
                    WindowState = WindowState.Normal;
                   
                }
                else
                {
                    _restoreMenuItem.IsEnabled = true;
                    _maximizeMenuItem.IsEnabled = false;
                    WindowState = WindowState.Maximized;                  
                }
            }

            else if (args.Command == ApplicationCommands.Help)
            {
                if (HelpButton == Visibility.Visible)
                {
                    OnHelpCommand();
                }
            }

            else if (args.Command == HalWindowCommands.OKHalMessageBox)
            {
                HalMessageBox.ResultMessage = HalMessageBoxResult.Ok;
                Close();
            }

            else if (args.Command == HalWindowCommands.YesHalMessageBox)
            {
                HalMessageBox.ResultMessage = HalMessageBoxResult.Yes;
                Close();
            }

            else if (args.Command == HalWindowCommands.NoHalMessageBox)
            {
                HalMessageBox.ResultMessage = HalMessageBoxResult.No;
                Close();
            }

            else if (args.Command == HalWindowCommands.CancelHalMessageBox)
            {
                HalMessageBox.ResultMessage = HalMessageBoxResult.Cancel;
                Close();
            }

            else if (args.Command == HalWindowCommands.CloseHalMessageBox)
            {
                HalMessageBox.ResultMessage = HalMessageBoxResult.Close;
            }

            else if (args.Command == ApplicationCommands.Close)
            {
                Close();
            }        
        }

        public static void SetRegistrySkin(string skinType)
        {
            //RegistryKey regKey = Registry.LocalMachine.OpenSubKey(SKIN_REGISTRY_PATH, true);
            //regKey.SetValue(SKIN_REGISTRY_KEY, skinType);
            //SkinOption = regKey.GetValue(SKIN_REGISTRY_KEY).ToString();             
            //regKey.Close();    
        }

        public static string GetRegistrySkin()
        {
            //RegistryKey regKey = Registry.LocalMachine.OpenSubKey(SKIN_REGISTRY_PATH, true);
            string skinName = SkinNames.Midnight;
            //if (regKey != null)
            //{
            //    if (!regKey.GetValue(SKIN_REGISTRY_KEY, "").Equals(SkinNames.Sunshine) && !regKey.GetValue(SKIN_REGISTRY_KEY, "").Equals(SkinNames.Midnight))
            //    {
            //        regKey.SetValue(SKIN_REGISTRY_KEY, skinName);
            //    }
            //    if (regKey.GetValue(SKIN_REGISTRY_KEY) != null)
            //    {
            //        skinName = regKey.GetValue(SKIN_REGISTRY_KEY).ToString();
            //    }
            //    regKey.Close();
            //}
            //else
            //    Registry.LocalMachine.CreateSubKey(SKIN_REGISTRY_PATH + "\\" + SKIN_REGISTRY_KEY);
            
            return skinName;
        }

        virtual public void HalWindow_HelpCommandUpdated()
        {
            // MLA: 3/21/2012 - Commenting out the body since this implementation is not complete.  Work for this is covered in VI. 125803.
            // Clients that derrive from SperryWindow have been 'overriding' the 'HalWindow_HelpCommandUpdated' method, so this body was never called.
            // However, clients like ToolReadApp, that creates an object of SperryWindow and a related event would see this empty dialog come up followed by the expected help.

            //Halliburton.Visualization.Dialogs.Hal_HelpWindow helpWindow = new Halliburton.Visualization.Dialogs.Hal_HelpWindow();
            //helpWindow.Owner = this;
            //string name = helpWindow.Owner.Title;
            //helpWindow.Title = name + "  Help";
            //helpWindow.ShowDialog();
        }

        private Path GetSizableBorder(string borderSegmentID)
        {
            Path sizingBorderSegment = (Path)_customFrame.Template.FindName(borderSegmentID, _customFrame);

            if (sizingBorderSegment != null)
            {
                sizingBorderSegment.MouseLeftButtonDown += (sender, args) =>
                {
                    if (WindowState != WindowState.Maximized)
                    {
                        Path borderSegment = (Path)sender;
                        _ptCursorOffset = GetCursorOffset(args.GetPosition(this), borderSegment);
                        borderSegment.CaptureMouse();
                    }
                };

                sizingBorderSegment.MouseLeftButtonUp += (sender, args) =>
                {
                    Path borderSegment = (Path)sender;
                    borderSegment.ReleaseMouseCapture();
                };

                sizingBorderSegment.MouseMove += (sender, args) =>
                {
                    Path borderSegment = (Path)sender;

                    if (borderSegment.IsMouseCaptured)
                    {
                        PerformResize(args.GetPosition(this), borderSegment);
                        if (this.Width < 400)
                        {
                            HalImage = Visibility.Hidden;
                        }
                        else
                        {
                            HalImage = Visibility.Visible;
                        }
                    }
                };
            }

            return sizingBorderSegment;
        }

        private Point GetCursorOffset(Point ptMousePosition, Path borderSegment)
        {
            Point ptOffset = new Point(0, 0);

            if (borderSegment == _sizingBorderLeft)
                ptOffset.X = ptMousePosition.X;

            else if (borderSegment == _sizingBorderTopLeft)
            {
                ptOffset.Y = ptMousePosition.Y;
                ptOffset.X = ptMousePosition.X;
            }

            else if (borderSegment == _sizingBorderTop)
                ptOffset.Y = ptMousePosition.Y;

            else if (borderSegment == _sizingBorderTopRight)
            {
                ptOffset.Y = ptMousePosition.Y;
                ptOffset.X = (Width - ptMousePosition.X);
            }

            else if (borderSegment == _sizingBorderRight)
                ptOffset.X = (Width - ptMousePosition.X);

            else if (borderSegment == _sizingBorderBottomRight)
            {
                ptOffset.X = (Width - ptMousePosition.X);
                ptOffset.Y = (Height - ptMousePosition.Y);
            }

            else if (borderSegment == _sizingBorderBottom)
                ptOffset.Y = Height - ptMousePosition.Y;

            else if (borderSegment == _sizingBorderBottomLeft)
            {
                ptOffset.Y = (Height - ptMousePosition.Y);
                ptOffset.X = ptMousePosition.X;
            }

            return ptOffset;
        }

        private void PerformResize(Point ptMousePosition, Path borderSegment)
        {
            if (borderSegment == _sizingBorderLeft)
            {
                Left += (ptMousePosition.X - _ptCursorOffset.X);
                if (Width <= ptMousePosition.X - _ptCursorOffset.X)
                    Width = 0;
                else
                    Width -= (ptMousePosition.X - _ptCursorOffset.X);
            }

            else if (borderSegment == _sizingBorderTopLeft)
            {
                Left += (ptMousePosition.X - _ptCursorOffset.X);
                if (Width <= ptMousePosition.X - _ptCursorOffset.X)
                    Width = 0;
                else
                    Width -= (ptMousePosition.X - _ptCursorOffset.X);
                Top += (ptMousePosition.Y - _ptCursorOffset.Y);
                if (Height <= ptMousePosition.Y - _ptCursorOffset.Y)
                    Height = 0;
                else
                    Height -= (ptMousePosition.Y - _ptCursorOffset.Y);
            }

            else if (borderSegment == _sizingBorderTop)
            {
                Top += (ptMousePosition.Y - _ptCursorOffset.Y);
                if (Height <= ptMousePosition.Y - _ptCursorOffset.Y)
                    Height = 0;
                else
                    Height -= (ptMousePosition.Y - _ptCursorOffset.Y);
            }

            else if (borderSegment == _sizingBorderTopRight)
            {
                 if (ptMousePosition.X - _ptCursorOffset.X <= 0)
                    Width = 0;
                else
                    Width = ptMousePosition.X - _ptCursorOffset.X;
                
                Top += (ptMousePosition.Y - _ptCursorOffset.Y);
                if (Height <= ptMousePosition.Y - _ptCursorOffset.Y)
                    Height = 0;
                else
                    Height -= (ptMousePosition.Y - _ptCursorOffset.Y);
            }

            else if (borderSegment == _sizingBorderRight)
            {
                if (ptMousePosition.X - _ptCursorOffset.X <= 0)
                    Width = 0;
                else
                    Width = ptMousePosition.X - _ptCursorOffset.X;
            }

            else if (borderSegment == _sizingBorderBottomRight)
            {
                if (ptMousePosition.X - _ptCursorOffset.X <= 0)
                    Width = 0;
                else
                    Width = ptMousePosition.X - _ptCursorOffset.X;
                if (ptMousePosition.Y - _ptCursorOffset.Y <= 0)
                    Height = 0;
                else
                    Height = ptMousePosition.Y - _ptCursorOffset.Y;
            }

            else if (borderSegment == _sizingBorderBottom)
            {
                if (ptMousePosition.Y - _ptCursorOffset.Y <= 0)
                    Height = 0;
                else
                    Height = ptMousePosition.Y - _ptCursorOffset.Y;
            }

            else if (borderSegment == _sizingBorderBottomLeft)
            {
                Left += (ptMousePosition.X - _ptCursorOffset.X);
                if (Width <= ptMousePosition.X - _ptCursorOffset.X)
                    Width = 0;
                else
                    Width -= (ptMousePosition.X - _ptCursorOffset.X);

                if (ptMousePosition.Y - _ptCursorOffset.Y <= 0)
                    Height = 0;
                else
                    Height = ptMousePosition.Y - _ptCursorOffset.Y;
            }
        }

        //******************* Handle maximized window does not cover taskbar **************************************
        void win_SourceInitialized(object sender, EventArgs e)
        {
            System.IntPtr handle = (new WinInterop.WindowInteropHelper(this)).Handle;
            WinInterop.HwndSource.FromHwnd(handle).AddHook(new WinInterop.HwndSourceHook(WindowProc));
        }
        [StructLayout(LayoutKind.Sequential)]
        internal struct WINDOWPOS
        {
            public IntPtr hwnd;
            public IntPtr hwndInsertAfter;
            public int x;
            public int y;
            public int cx;
            public int cy;
            public int flags;
        }
        private static System.IntPtr WindowProc(
              System.IntPtr hwnd,
              int msg,
              System.IntPtr wParam,
              System.IntPtr lParam,
              ref bool handled)
        {
            switch (msg)
            {
                case 0x0024:
                    WmGetMinMaxInfo(hwnd, lParam);
                    WINDOWPOS pos = (WINDOWPOS)Marshal.PtrToStructure(lParam, typeof(WINDOWPOS));
                    if ((pos.flags & 0x2) != 0 || (Window)HwndSource.FromHwnd(hwnd).RootVisual == null)
                    {
                        return IntPtr.Zero;
                    }

                    bool changedPos = false;

                    if (pos.cx < m_nMinWidth) { pos.cx = (int)m_nMinWidth; changedPos = true; }
                    if (pos.cy < m_nMinHeight) { pos.cy = (int)m_nMinHeight; changedPos = true; }

                    if (!changedPos)
                    {
                        return IntPtr.Zero;
                    }

                    Marshal.StructureToPtr(pos, lParam, true);
                    handled = true;
                    break;
            }

            return (System.IntPtr)0;
        }
        private static void WmGetMinMaxInfo(System.IntPtr hwnd, System.IntPtr lParam)
        {
            
            MINMAXINFO mmi = (MINMAXINFO)Marshal.PtrToStructure(lParam, typeof(MINMAXINFO));

            // Adjust the maximized size and position to fit the work area of the correct monitor
            int MONITOR_DEFAULTTONEAREST =0x00000002;
            System.IntPtr monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);

            if (monitor != System.IntPtr.Zero)
            {
                
                MONITORINFO monitorInfo = new MONITORINFO();
                GetMonitorInfo(monitor, monitorInfo);
                RECT rcWorkArea = monitorInfo.rcWork;
                RECT rcMonitorArea = monitorInfo.rcMonitor;
                mmi.ptMaxPosition.x = Math.Abs(rcWorkArea.left - rcMonitorArea.left);
                mmi.ptMaxPosition.y = Math.Abs(rcWorkArea.top - rcMonitorArea.top);
                mmi.ptMaxSize.x = Math.Abs(rcWorkArea.right - rcWorkArea.left);
                mmi.ptMaxSize.y = Math.Abs(rcWorkArea.bottom - rcWorkArea.top);
            }

            Marshal.StructureToPtr(mmi, lParam, true);
        }


        /// <summary>
        /// POINT aka POINTAPI
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            /// <summary>
            /// x coordinate of point.
            /// </summary>
            public int x;
            /// <summary>
            /// y coordinate of point.
            /// </summary>
            public int y;

            /// <summary>
            /// Construct a point of coordinates (x,y).
            /// </summary>
            public POINT(int x, int y)
            {
                this.x = x;
                this.y = y;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MINMAXINFO
        {
            public  POINT ptReserved;
            public  POINT ptMaxSize;
            public  POINT ptMaxPosition;
            public  POINT ptMinTrackSize;
            public  POINT ptMaxTrackSize;
        }; 

        /// <summary>
        /// </summary>
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public class MONITORINFO
        {
            /// <summary>
            /// </summary>            
            public int cbSize = Marshal.SizeOf(typeof(MONITORINFO));

            /// <summary>
            /// </summary>            
            public RECT rcMonitor = new RECT();

            /// <summary>
            /// </summary>            
            public RECT rcWork = new RECT();

            /// <summary>
            /// </summary>            
            public int dwFlags = 0;
        }


        /// <summary> Win32 </summary>
        [StructLayout(LayoutKind.Sequential, Pack = 0)]
        public struct RECT
        {
            /// <summary> Win32 </summary>
            public int left;
            /// <summary> Win32 </summary>
            public int top;
            /// <summary> Win32 </summary>
            public int right;
            /// <summary> Win32 </summary>
            public int bottom;

            /// <summary> Win32 </summary>
            public static readonly RECT Empty = new RECT();

            /// <summary> Win32 </summary>
            public int Width
            {
                get { return Math.Abs(right - left); }  // Abs needed for BIDI OS
            }
            /// <summary> Win32 </summary>
            public int Height
            {
                get { return bottom - top; }
            }

            /// <summary> Win32 </summary>
            public RECT(int left, int top, int right, int bottom)
            {
                this.left = left;
                this.top = top;
                this.right = right;
                this.bottom = bottom;
            }


            /// <summary> Win32 </summary>
            public RECT(RECT rcSrc)
            {
                this.left = rcSrc.left;
                this.top = rcSrc.top;
                this.right = rcSrc.right;
                this.bottom = rcSrc.bottom;
            }

            /// <summary> Win32 </summary>
            public bool IsEmpty
            {
                get
                {
                    // BUGBUG : On Bidi OS (hebrew arabic) left > right
                    return left >= right || top >= bottom;
                }
            }
            /// <summary> Return a user friendly representation of this struct </summary>
            public override string ToString()
            {
                if (this == RECT.Empty) { return "RECT {Empty}"; }
                return "RECT { left : " + left + " / top : " + top + " / right : " + right + " / bottom : " + bottom + " }";
            }

            /// <summary> Determine if 2 RECT are equal (deep compare) </summary>
            public override bool Equals(object obj)
            {
                if (!(obj is Rect)) { return false; }
                return (this == (RECT)obj);
            }

            /// <summary>Return the HashCode for this struct (not garanteed to be unique)</summary>
            public override int GetHashCode()
            {
                return left.GetHashCode() + top.GetHashCode() + right.GetHashCode() + bottom.GetHashCode();
            }


            /// <summary> Determine if 2 RECT are equal (deep compare)</summary>
            public static bool operator ==(RECT rect1, RECT rect2)
            {
                return (rect1.left == rect2.left && rect1.top == rect2.top && rect1.right == rect2.right && rect1.bottom == rect2.bottom);
            }

            /// <summary> Determine if 2 RECT are different(deep compare)</summary>
            public static bool operator !=(RECT rect1, RECT rect2)
            {
                return !(rect1 == rect2);
            }


        }

        [DllImport("user32")]
        internal static extern bool GetMonitorInfo(IntPtr hMonitor, MONITORINFO   lpmi);

        /// <summary>
        /// 
        /// </summary>
        [DllImport("User32")]
        internal static extern IntPtr MonitorFromWindow(IntPtr handle, int flags);

      
    }
    

}


