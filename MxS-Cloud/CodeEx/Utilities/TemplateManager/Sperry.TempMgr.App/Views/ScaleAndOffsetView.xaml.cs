using System;
using System.ComponentModel.Composition;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Sperry.TempMgr.App.Views
{
    /// <summary>
    /// Interaction logic for ScaleAndOffsetView.xaml
    /// </summary>
    [Export(typeof(IScaleAndOffsetView)), PartCreationPolicy(CreationPolicy.NonShared)]
    
    public partial class ScaleAndOffsetView : Window, IScaleAndOffsetView
    {
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public ScaleAndOffsetView()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) & ~WS_SYSMENU);
        }
    }
}