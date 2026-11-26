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
    /// Interaction logic for HalFinishButton.xaml
    /// </summary>
    public partial class HalFinishButton : HalButtonBase
    {
        public HalFinishButton()
        {
            InitializeComponent();
        }

        static HalFinishButton()
        {
            // override the command property metadata in static constructor.
            HalButtonBase.CommandProperty.OverrideMetadata(typeof(HalFinishButton), new PropertyMetadata((ICommand)null, new PropertyChangedCallback(CommandChanged)));
            HalButtonBase.CommandParameterProperty.OverrideMetadata(typeof(HalFinishButton), new FrameworkPropertyMetadata((object)null));
            HalButtonBase.CommandTargetProperty.OverrideMetadata(typeof(HalFinishButton), new FrameworkPropertyMetadata((IInputElement)null));
        }
    }
}
