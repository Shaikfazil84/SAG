using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace Halliburton.Visualization
{
    partial class HalMenuSupport : ResourceDictionary
    {
        private void OnMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ContextMenu cm = (ContextMenu)sender;
            MenuItem mi = (MenuItem)cm.PlacementTarget;

            if (mi != null)
                _mi.Command.Execute(mi);
        }      
    }
}
