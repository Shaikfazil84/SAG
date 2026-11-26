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
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Halliburton.Visualization.Dialogs
{
    /// <summary>
    /// Interaction logic for HalWaiting.xaml
    /// </summary>
    public partial class HalWaiting : Window
    {
        public HalWaiting()
        {
            InitializeComponent();
              _rotation = FindResource("RotationStoryboard") as Storyboard;
        }
  
        private bool _isHidden = false;
        private Storyboard _rotation;

        public string Message
        {
            set
            {
                _message.Text = value;
                this.UpdateLayout();
            }
        }

        public HalWaiting(bool isHidden)
            : this()
        {
            _isHidden = isHidden;
        }

        public HalWaiting(string message)
            : this()
        {
            _message.Text = message;
        }

        private void _rotator_Loaded(object sender, RoutedEventArgs e)
        {
            if (!_isHidden && _rotation != null)
            {
                _rotation.Begin(this);
            }
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!_isHidden && _rotation != null)
            {
                _rotation.Stop(this);
            }
        }
    }
}
