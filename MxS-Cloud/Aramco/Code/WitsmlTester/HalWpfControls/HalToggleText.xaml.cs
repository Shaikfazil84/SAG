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
    /// Interaction logic for ToggleText.xaml
    /// </summary>
    public partial class HalToggleText : UserControl
    {
        public HalToggleText()
        {
            InitializeComponent();
        }

        private int _option;

        private string _text1 = "On";
        public string Text1
        {
            get { return _text1; }
            set
            {
                _text1 = value;
            }
        }

        private string _text2 = "Off";
        public string Text2
        {
            get { return _text2; }
            set
            {
                _text2 = value;
            }
        }
        public static readonly DependencyProperty ToggleTextSelectedProperty
                = DependencyProperty.Register("ToggleTextSelected", typeof(string), typeof(HalToggleText),new FrameworkPropertyMetadata("On"));

        public string ToggleTextSelected
        {
            get { return (string)GetValue(ToggleTextSelectedProperty); }
            set { SetValue(ToggleTextSelectedProperty, value); }
        }

        private void ToggleText_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (ToggleTextBlock.Text == Text1)
            {
                ToggleTextBlock.Text = Text2;
                ToggleTextSelected = Text2;
            }
            else
            {
                ToggleTextBlock.Text = Text1;
                ToggleTextSelected = Text1;
            }
        }
    }
}
