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
    /// Interaction logic for HalLinkButton.xaml
    /// </summary>
    public partial class HalLinkButton : HalButtonBase
    {
        public HalLinkButton()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty ContentProperty
                = DependencyProperty.Register("Content", typeof(string), typeof(HalLinkButton), new FrameworkPropertyMetadata("LinkButton"));

        public string Content
        {
            get { return (string)GetValue(ContentProperty); }
            set { SetValue(ContentProperty, value); }
        }

        static HalLinkButton()
        {
            // override the command property metadata in static constructor.
            HalButtonBase.CommandProperty.OverrideMetadata(typeof(HalLinkButton), new PropertyMetadata((ICommand)null, new PropertyChangedCallback(CommandChanged)));
            HalButtonBase.CommandParameterProperty.OverrideMetadata(typeof(HalLinkButton), new FrameworkPropertyMetadata((object)null));
            HalButtonBase.CommandTargetProperty.OverrideMetadata(typeof(HalLinkButton), new FrameworkPropertyMetadata((IInputElement)null));
        }
    }
}
