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
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace Halliburton.Visualization
{
    /// <summary>
    /// Interaction logic for HalMenuUC.xaml
    /// </summary>
    public partial class HalMenuUC : UserControl
    {
        Dictionary<string, MenuItem> _menuItemOnToolBarCol = new Dictionary<string, MenuItem>();             
        Button _butonOnToolBar = new Button();
        MenuItem _menuItemAddToToolBar = new MenuItem();
       
        public HalMenuUC()
        {
            InitializeComponent();
            //this._mn.SetBinding(Menu.ItemsSourceProperty, new Binding());
        }

        private Boolean _showAddingMenuItemToToolBarContextMenu = true;
        public Boolean ShowAddingMenuItemToToolBarContextMenu
        {
            get { return _showAddingMenuItemToToolBarContextMenu; }
            set { _showAddingMenuItemToToolBarContextMenu = value; }
        }

        private string _configfilePath = "";
        public string ConfigFilePath
        {
            get { return _configfilePath; }
            set { _configfilePath = value; }
        }

        public ItemCollection HalMenu
        {
            get { return this._mn.Items; }
        }

        public ItemCollection ToolBarItems
        {
            get { return this._toolBar.Items; }
        }

        public static readonly DependencyProperty ToolBarVisibilityProperty
          = DependencyProperty.Register("ToolBarVisibility", typeof(Visibility), typeof(HalMenuUC), new FrameworkPropertyMetadata(Visibility.Collapsed));

        public Visibility ToolBarVisibility
        {
            get { return (Visibility)GetValue(ToolBarVisibilityProperty); }
            set { SetValue(ToolBarVisibilityProperty, value); }
        }

        private void HalMenuUC_Loaded(object sender, RoutedEventArgs e)
        {           
            List<string> menuItemOnToolBarPaths = new List<string>();
            if (File.Exists(ConfigFilePath))
               menuItemOnToolBarPaths = DeSerializePathsOfMenuItemOnToolBar();
        
            ItemCollection menuItemCol = HalMenu;           
            if (menuItemCol != null) 
            {
                Dictionary<string, MenuItem> endMenuItemsCol = new Dictionary<string, MenuItem>();
                if (menuItemOnToolBarPaths.Count > 0)
                    foreach(MenuItem menuItem in menuItemCol)
                        endMenuItemsCol = GetEndMenuItems(menuItem, endMenuItemsCol);

                foreach (string menuItemOnToolBarPath in menuItemOnToolBarPaths)
                {
                    MenuItem item = new MenuItem();
                    if(endMenuItemsCol.TryGetValue(menuItemOnToolBarPath, out item))
                        AddItemToNewToolBar(item);
                }            

                if (_showAddingMenuItemToToolBarContextMenu == false)
                    foreach (MenuItem endMenuItem in endMenuItemsCol.Values)
                        endMenuItem.ContextMenu = null;
                else
                    foreach (MenuItem endMenuItem in endMenuItemsCol.Values)
                        endMenuItem.MouseRightButtonUp += new MouseButtonEventHandler(endMenuItem_MouseRightButtonUp);
            }
        }

        private Dictionary<string, MenuItem> GetEndMenuItems(MenuItem menuItem, Dictionary<string, MenuItem> endMenuItemsCol)
        {
            string pathtemp = "";
            GetEndMenuItemRecursive(menuItem, endMenuItemsCol,pathtemp);
            return endMenuItemsCol;
        }

        private string GetEndMenuItemRecursive(MenuItem menuItem, Dictionary<string, MenuItem> endMenuItemsCol,string path)
        {
            if (menuItem.Items.Count == 0)
                return (string)menuItem.Header;

            for (int i = 0; i < menuItem.Items.Count; i++)
            {
                string parentPath = path;
                path = path + menuItem.Header + "|";
                string str = GetEndMenuItemRecursive((MenuItem)menuItem.Items[i], endMenuItemsCol, path);
                if (str != null && str != (string)menuItem.Header)
                {
                    MenuItem mi = (MenuItem)menuItem.Items[i];
                    endMenuItemsCol.Add(path + str, mi);
                }
                path = parentPath;
            }
            path = "";
            return null;
        }

        void AddItemToNewToolBar(MenuItem menuItem)
        {
            if (menuItem != null)
            {
                string path = (string)menuItem.Header;
                MenuItem parent = (MenuItem)menuItem.Parent;
                while (parent != null)
                {
                    path = parent.Header + "|" + path;
                    if (parent.Parent is MenuItem)
                        parent = (MenuItem)parent.Parent;
                    else
                        parent = null;
                }

                Button itemButtonOnToolBar = new Button();
                Image image = new Image();
                Image icon = (Image)menuItem.Icon;
                if (icon != null)
                {
                    image.Source = icon.Source;
                    image.Height = 20;
                    image.Width = 20;
                    itemButtonOnToolBar.Content = image;
                }
                else
                    itemButtonOnToolBar.Content = (string)menuItem.Header;

                itemButtonOnToolBar.Tag = path;
                if (!_menuItemOnToolBarCol.ContainsKey(path))
                {
                    ToolBarItems.Add(itemButtonOnToolBar);
                    _menuItemOnToolBarCol.Add(path, menuItem);
                    SerializePathsOfMenuItemOnToolBar();
                }

                itemButtonOnToolBar.Click += new RoutedEventHandler(itemButtonOnToolBar_Click);
                itemButtonOnToolBar.MouseRightButtonUp += new MouseButtonEventHandler(itemButtonOnToolBar_MouseRightButtonUp);
                ToolBarVisibility = Visibility.Visible;
            }
        }

        void itemButtonOnToolBar_Click(object sender, RoutedEventArgs e)
        {
            MenuItem menuItem;
            Button button = (Button)sender;
            _menuItemOnToolBarCol.TryGetValue((string)button.Tag, out menuItem);
            menuItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent, menuItem));
        }

        void endMenuItem_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            MenuItem mi = new MenuItem();
            mi.Header = "Add To ToolBar";
            ContextMenu contextMenuToAddToToolBar = new ContextMenu();
            contextMenuToAddToToolBar.Items.Add(mi);
            mi.Click += new RoutedEventHandler(AddToToolBar_Click);

            e.Handled = true;
            MenuItem endMenuItem = (MenuItem)sender;
            contextMenuToAddToToolBar.PlacementTarget = endMenuItem;
            contextMenuToAddToToolBar.IsOpen = true;
            _menuItemAddToToolBar = endMenuItem;
        }

        void AddToToolBar_Click(object sender, RoutedEventArgs e)
        {
            AddItemToNewToolBar(_menuItemAddToToolBar);
        }

        void itemButtonOnToolBar_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            MenuItem mi = new MenuItem();
            mi.Header = "Remove ToolBar Button";
            mi.Click += new RoutedEventHandler(RemoveItemOnToolBarClick_Click);
            ContextMenu contextMenuToRemoveToolBarItem = new ContextMenu();
            contextMenuToRemoveToolBarItem.Items.Add(mi);

            e.Handled = true;
            Button bt = (Button)sender;
            contextMenuToRemoveToolBarItem.PlacementTarget = bt;
            contextMenuToRemoveToolBarItem.IsOpen = true;
            _butonOnToolBar = bt;
        }

        void RemoveItemOnToolBarClick_Click(object sender, RoutedEventArgs e)
        {
            ToolBarItems.Remove(_butonOnToolBar);
            _menuItemOnToolBarCol.Remove((_butonOnToolBar.Tag).ToString());
            SerializePathsOfMenuItemOnToolBar();

            if (_menuItemOnToolBarCol.Count == 0)
               ToolBarVisibility = Visibility.Collapsed;
        }

        private void SerializePathsOfMenuItemOnToolBar()
        {
            if (File.Exists(ConfigFilePath))
            {
                ObjectToSerialize obj = new ObjectToSerialize();
                obj.Paths = _menuItemOnToolBarCol.Keys.ToList<string>();
                Serializer serializer = new Serializer();
                serializer.SerializeObject(ConfigFilePath, obj);
            }
        }

        private List<string> DeSerializePathsOfMenuItemOnToolBar()
        {
            ObjectToSerialize obj = new ObjectToSerialize();
            Serializer serializer = new Serializer();
            obj = serializer.DeSerializeObject(ConfigFilePath);
            return obj.Paths;
        }    
    }

    [Serializable()]
    public class ObjectToSerialize
    {
        List<string> paths;
        public List<string> Paths
        {
            get { return paths; }
            set { paths = value; }
        }

        public ObjectToSerialize()
        {
        }
    }

    public class Serializer
    {
        public Serializer()
        {
        }

        public void SerializeObject(string filename, ObjectToSerialize objectToSerialize)
        {
            Stream stream = File.Open(filename, FileMode.Create);
            BinaryFormatter bFormatter = new BinaryFormatter();
            bFormatter.Serialize(stream, objectToSerialize);
            stream.Close();
        }

        public ObjectToSerialize DeSerializeObject(string filename)
        {
            ObjectToSerialize objectToSerialize;
            Stream stream = File.Open(filename, FileMode.Open);
            BinaryFormatter bFormatter = new BinaryFormatter();
            objectToSerialize = (ObjectToSerialize)bFormatter.Deserialize(stream);
            stream.Close();
            return objectToSerialize;
        }
    }
}
