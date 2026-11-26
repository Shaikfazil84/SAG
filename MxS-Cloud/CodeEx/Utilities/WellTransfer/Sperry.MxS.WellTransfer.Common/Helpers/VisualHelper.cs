using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Media;
using System.Xml;
using System.Windows;
using System.Windows.Markup;
using Application = System.Windows.Application;

namespace Sperry.MxS.WellTransfer.Common.Helpers
{
    public static class VisualHelper
    {
        public static T GetFirstParentForChild<T>(DependencyObject child)
            where T : class
        {
            if (child == null)
            {
                return null;
            }

            var candidate = child as T;
            return candidate ?? GetFirstParentForChild<T>(VisualTreeHelper.GetParent(child));
        }

        public static T GetVisualAncestor<T>(this DependencyObject d) where T : class
        {
            DependencyObject item = VisualTreeHelper.GetParent(d);

            while (item != null)
            {
                T itemAsT = item as T;
                if (itemAsT != null) return itemAsT;
                item = VisualTreeHelper.GetParent(item);
            }

            return null;
        }

        public static DependencyObject GetVisualAncestor(this DependencyObject d, Type type)
        {
            DependencyObject item = VisualTreeHelper.GetParent(d);

            while (item != null)
            {
                if (item.GetType() == type) return item;
                item = VisualTreeHelper.GetParent(item);
            }

            return null;
        }

        public static T GetVisualDescendent<T>(this DependencyObject d) where T : DependencyObject
        {
            return d.GetVisualDescendents<T>().FirstOrDefault();
        }

        public static IEnumerable<T> GetVisualDescendents<T>(this DependencyObject d) where T : DependencyObject
        {
            int childCount = VisualTreeHelper.GetChildrenCount(d);

            for (int n = 0; n < childCount; n++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(d, n);

                if (child is T)
                {
                    yield return (T)child;
                }

                foreach (T match in GetVisualDescendents<T>(child))
                {
                    yield return match;
                }
            }

            yield break;
        }

        public static Visual GetDescendantByType(Visual element, Type type)
        {
            if (element == null) return null;
            if (element.GetType() == type) return element;
            Visual foundElement = null;
            if (element is FrameworkElement)
            {
                (element as FrameworkElement).ApplyTemplate();
            }
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
            {
                Visual visual = VisualTreeHelper.GetChild(element, i) as Visual;
                foundElement = GetDescendantByType(visual, type);
                if (foundElement != null)
                    break;
            }
            return foundElement;
        }

        public static T DeepCopy<T>(FrameworkElement element)
        {
            if (element == null)
                return default(T);

            var symbolXaml = XamlWriter.Save(element);
            var stringReader = new System.IO.StringReader(symbolXaml);
            var xmlReader = XmlReader.Create(stringReader);
            return (T)XamlReader.Load(xmlReader);
        }

        public static Window GetTopMostWindow()
        {
            //var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.IsActive);
            //if(window==null)
            var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.OwnedWindows.Count == 0 &&
                                                                                          x.GetType().Name !=
                                                                                          "DockableFloatingWindow" &&
                                                                                          x.GetType().Name !=
                                                                                          "OverlayWindow" &&
                                                                                          x.GetType().Name !=
                                                                                          "DocumentFloatingWindow" &&
                                                                                          x.GetType().Name !=
                                                                                          "FlyoutPaneWindow" &&
                                                                                          x.IsVisible);
            if (window == null)
                window = Application.Current.Windows.OfType<Window>().FirstOrDefault(x => x.GetType().Name == "Shell");
            return window;
        }
    }
}
