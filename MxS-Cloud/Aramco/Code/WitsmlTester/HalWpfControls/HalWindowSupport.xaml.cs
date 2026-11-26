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
using Halliburton.Visualization;
using System.ComponentModel;

namespace Halliburton.Visualization
{
    partial class HalWindowSupport : ResourceDictionary
    {
        //Skin _skin = new Skin();
       public HalWindowSupport()
        {
            InitializeComponent();
        }

        private void OnSelectSkin_Click(object sender, RoutedEventArgs e)
        {
            MenuItem item = e.OriginalSource as MenuItem;
            ContextMenu contextMenu = sender as ContextMenu;

            // update the checkstate of menuitem      
            foreach (MenuItem mi in contextMenu.Items)
            {
                mi.IsChecked = (mi == item);
            }
          
        }

    }


   //public class Skin : DependencyObject
   //{
   //    //binding xmal instance to this instance
   //    private static Skin _This;
   //    public static Skin This { get { return _This; } }
   //    public Skin()
   //    {
   //        _This = this;
   //    }
   //    public static DependencyProperty SkinOptionProperty =
   //     DependencyProperty.Register("SkinOption", typeof(string), typeof(Skin), new FrameworkPropertyMetadata("Default"));

   //    public string SkinOption
   //    {
   //        get { return (string)(GetValue(SkinOptionProperty)); }
   //        set { SetValue(SkinOptionProperty, value); }
   //    }
   //    //private string _skinOption = "Default";
   //    //public string SkinOption
   //    //{
   //    //    get { return _skinOption; }
   //    //    set
   //    //    {
   //    //        if (_skinOption != value)
   //    //        {
   //    //            _skinOption = value;
   //    //            this.OnPropertyChanged("SkinOption");
   //    //        }
   //    //    }
   //    //}

   //    //public event PropertyChangedEventHandler PropertyChanged;
   //    //protected void OnPropertyChanged(string propertyName)
   //    //{
   //    //    if (PropertyChanged != null)      
   //    //         PropertyChanged(this, new PropertyChangedEventArgs(propertyName));     
   //    //}
   //}
}
