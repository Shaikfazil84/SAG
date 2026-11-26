using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace Halliburton.Visualization
{
    public class DroppedItemRoutedEventArgs : RoutedEventArgs
    {
        public DroppedItemRoutedEventArgs()
            : base()
        { }

        public DroppedItemRoutedEventArgs(RoutedEvent routedEvent)
            : base(routedEvent)
        {

        }

        public DroppedItemRoutedEventArgs(RoutedEvent routedEvent, object source)
            :base(routedEvent, source)
        {

        }

        public int IndexRemoved
        {
            get;
            set;
        }

        public int IndexAdded
        {
            get;
            set;
        }
    }
}
