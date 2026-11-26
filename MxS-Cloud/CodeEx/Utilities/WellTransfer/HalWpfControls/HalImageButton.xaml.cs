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
    /// Interaction logic for HalImageButton.xaml
    /// </summary>
    public partial class HalImageButton : UserControl
    {
        public HalImageButton()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty CommandProperty
            = DependencyProperty.Register("Command", typeof(ICommand), typeof(HalImageButton), new FrameworkPropertyMetadata(new RoutedCommand("ImageCommand", typeof(HalImageButton))));

        public ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        public static readonly DependencyProperty CommandParameterProperty
          = DependencyProperty.Register("CommandParameter", typeof(object), typeof(HalImageButton), new FrameworkPropertyMetadata((object)null));

        public object CommandParameter
        {
            get { return (object)GetValue(CommandParameterProperty); }
            set { SetValue(CommandParameterProperty, value); }
        }

        public static readonly DependencyProperty ImageSourceProperty
              = DependencyProperty.Register("ImageSource", typeof(object), typeof(HalImageButton), new FrameworkPropertyMetadata(ImageSourceCallBack, ImageSourceCoerceCallback));

        public object ImageSource
        {
            get { return (object)GetValue(ImageSourceProperty); }
            set { SetValue(ImageSourceProperty, value); }
        }

        private static void ImageSourceCallBack(DependencyObject obj, DependencyPropertyChangedEventArgs e) { }
      
        private static object ImageSourceCoerceCallback(DependencyObject obj, object o)
        {
            ImageSource imgSrc = null;
            if (o is string)
                imgSrc = new BitmapImage(SperryUtils.ConstructUri(o.ToString(), UriKind.RelativeOrAbsolute));
            else if (o is Image && ((Image)o).Source != null)
                imgSrc = ((Image)o).Source;
     
            return imgSrc;
        }
        
        public delegate void ClickHandler(object sender, EventArgs e);
        public event EventHandler Click;

        private void _image_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            //BindingCommand();
            ScaleTransform scaleTransform = new ScaleTransform();
            scaleTransform.ScaleX = 0.9;
            scaleTransform.ScaleY = 0.9;
            _image.RenderTransform = scaleTransform;
        }

        private void _image_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ScaleTransform scaleTransform = new ScaleTransform();
            scaleTransform.ScaleX = 1;
            scaleTransform.ScaleY = 1;
            _image.RenderTransform = scaleTransform;

            if (this.Click != null)
                this.Click(this, e); 
        }

        // The Command property of the KeyBinding/MouseBinding class doesn't support data binding.This issue is going to be solved in .NET 4.0.
        //(from http://social.msdn.microsoft.com/forums/en-US/wpf/thread/3e5def98-d9e0-4afb-80da-1959cf36a8f7/)
        // This is a workaround for the problem in 2008
        //private void BindingCommand()
        //{
        //    MouseBinding mouseBinding = (MouseBinding)_image.FindName("_mouseBinding");
        //    mouseBinding.Command = Command;
        //    mouseBinding.CommandParameter = CommandParameter;
        //}   

    }     
   
}
