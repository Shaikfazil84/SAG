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
using System.Windows.Media.Imaging;
using Halliburton.Visualization.Dialogs;
using Halliburton.Visualization;

namespace Halliburton.Visualization
{
    public class SperryWindow:HalWindow
    {
        public SperryWindow()
        {
            string source = "/Sperry.RTS.DataWriter.HalWpfControls;component/Images/Sperry_Horz.png";
            Uri imageUri = SperryUtils.ConstructUri(source, UriKind.RelativeOrAbsolute);
            HalImageSource = new BitmapImage(imageUri);
        }
    }
}
