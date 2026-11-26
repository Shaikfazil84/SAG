
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Halliburton.Visualization
{
    public class HalWindowCommands
    {
        public static readonly ICommand MinimizeWindow = new RoutedCommand("MinimizeWindowCommand", typeof(HalWindowCommands));
        public static readonly ICommand MaximizeWindow = new RoutedCommand("MaximizeWindowCommand", typeof(HalWindowCommands));
        public static readonly ICommand OKHalMessageBox = new RoutedCommand("OKHalMessageBoxCommand", typeof(HalWindowCommands));
        public static readonly ICommand YesHalMessageBox = new RoutedCommand("YesHalMessageBoxCommand", typeof(HalWindowCommands));
        public static readonly ICommand NoHalMessageBox = new RoutedCommand("NoHalMessageBoxCommand", typeof(HalWindowCommands));
        public static readonly ICommand CancelHalMessageBox = new RoutedCommand("CancelHalMessageBoxCommand", typeof(HalWindowCommands));
        public static readonly ICommand CloseHalMessageBox = new RoutedCommand("CloseHalMessageBoxCommand", typeof(HalWindowCommands));
    }
}
