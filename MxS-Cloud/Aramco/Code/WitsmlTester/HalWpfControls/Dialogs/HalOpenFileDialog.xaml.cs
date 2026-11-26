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
using System.Windows.Shapes;
using Halliburton.Visualization;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;

namespace Halliburton.Visualization.Dialogs
{
    /// <summary>
    /// Interaction logic for HalOpenFileDialog.xaml
    /// </summary>
    public partial class HalOpenFileDialog : HalWindow
    {
        private OFDTreeViewItem _currentItem;
        private List<OFDTreeViewItem> _selectedItemList = new List<OFDTreeViewItem>();
        private List<OFDTreeViewItem> _defaultDesktopItemList = new List<OFDTreeViewItem>();
        private Dictionary<string, string> _filterList = new Dictionary<string, string>();
        private string[] _filterExts = ".".Split(';');

        public ObservableCollection<OFDTreeViewItem> _listBoxCols = new ObservableCollection<OFDTreeViewItem>();
        public ObservableCollection<OFDTreeViewItem> ListBoxCols 
        { 
            get 
            { 
                return _listBoxCols; 
            } 
            set 
            { 
                _listBoxCols = value; 
            } 
        }

        private ObservableCollection<string> _fileComboBoxList = new ObservableCollection<string>();
        public ObservableCollection<string> FileComboBoxList
        {
            get
            {
                return _fileComboBoxList;
            }
            set
            {
                _fileComboBoxList = value;
            }
        }

        private ObservableCollection<string> _filerLabelList = new ObservableCollection<string>();
        public ObservableCollection<string> FilerLabelList
        {
            get { return _filerLabelList; }
            set { _filerLabelList = value; }
        }

        private ObservableCollection<string> _fileNames = new ObservableCollection<string>();
        public ObservableCollection<string> FileNames
        {
            get { return _fileNames; }
            set { _fileNames = value; }
        }

        private bool _multiselect = false;
        public bool Multiselect
        {
            get { return _multiselect; }
            set 
            { 
                _multiselect = value;
                OnSelectMultiple();
            }
        }

        private string _initialdirectory = "";
        public string InitialDirectory 
        {
            get { return _initialdirectory; }
            set { _initialdirectory = value; }
        }


        public ObservableCollection<OFDTreeViewItem> _specialListBoxCols = new ObservableCollection<OFDTreeViewItem>();
        public ObservableCollection<OFDTreeViewItem> SpecialListBoxCols 
        { 
            get 
            { 
                return _specialListBoxCols; 
            } 
            set 
            { 
                _specialListBoxCols = value; 
            } 
        }

        private string _filter = "";
        public string Filter
        {
            get { return _filter; }
            set 
            {
                if (_filter != value)
                {
                    _filter = value;
                    OnFilterChanged(value);
                }
            }
        }
    
        public static readonly DependencyProperty SelectedFullPathProperty
         = DependencyProperty.Register("SelectedFullPath", typeof(string), typeof(HalOpenFileDialog), new FrameworkPropertyMetadata("", new PropertyChangedCallback(OnSelectedFileNameChanged)));

        public string SelectedFullPath
        {
            get { return (string)GetValue(SelectedFullPathProperty); }
            set { SetValue(SelectedFullPathProperty, value); }
        }

        public static readonly DependencyProperty SelectedFileNameProperty
       = DependencyProperty.Register("SelectedFileName", typeof(string), typeof(HalOpenFileDialog), new FrameworkPropertyMetadata("", new PropertyChangedCallback(OnSelectedFileNameChanged)));

        public string SelectedFileName
        {
            get { return (string)GetValue(SelectedFileNameProperty); }
            set { SetValue(SelectedFileNameProperty, value); }
        }


        public static readonly DependencyProperty CurrentSelectedFileParentDirectoryProperty
        = DependencyProperty.Register("CurrentSelectedFileParentDirectory", typeof(string), typeof(HalOpenFileDialog), new FrameworkPropertyMetadata(""));

        public string CurrentSelectedFileParentDirectory
        {
            get { return (string)GetValue(CurrentSelectedFileParentDirectoryProperty); }
            set { SetValue(CurrentSelectedFileParentDirectoryProperty, value); }
        }      

        public HalOpenFileDialog()
        {
            InitializeComponent();
        }
      
        private static void OnSelectedFileNameChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            HalOpenFileDialog halOpenFileDialog = (HalOpenFileDialog)sender;
            if (e.NewValue != null)
                halOpenFileDialog.OnSelectedFileNameChanged(e.OldValue, e.NewValue);
        }

        void OnSelectedFileNameChanged(object oldValue, object newValue)
        {
          _fileNameComboBox.Text = newValue.ToString();
        }

        void OnSelectMultiple()
        {
            if (_multiselect)
            {
                _listBox.SelectionMode = SelectionMode.Multiple;
            }
            else
            {
                _listBox.SelectionMode = SelectionMode.Single;
            }
        }

        private void OnFilterChanged(string value)
        {
            string filter = Filter;
            _filterList = new Dictionary<string, string>();
            
            while (filter.Contains('|'))
            {
                char[] delimiter = "|".ToCharArray();
                string[] splitWord = filter.Split(delimiter, 2);
                string label = splitWord[0];
                FilerLabelList.Add(label);
                if (splitWord[1].Contains('|'))
                {
                    splitWord = splitWord[1].Split(delimiter, 2);
                    _filterList.Add(label,splitWord[0]);
                    filter = splitWord[1];
                }
                else
                {
                    _filterList.Add(label, splitWord[1]);
                    filter = "";
                }
            }
        }

        private void BuildInitialTreeView()
        {
            OFDTreeViewItem recentItems = AddTVIAndReturnAddedItem(Environment.GetFolderPath(Environment.SpecialFolder.Recent), "My Recent Documents", @"/MaxSurvey.Agent.HalWpfControls;component/Images/recentDocsTemp.png",null);
            SpecialListBoxCols.Add(recentItems);

            OFDTreeViewItem desktopItem = AddTVIAndReturnAddedItem(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Desktop", @"/MaxSurvey.Agent.HalWpfControls;component/Images/Desktop.png",null);
            SpecialListBoxCols.Add(desktopItem);

            _comboBox.IsDropDownOpen = true;        
            desktopItem.IsSelected = true;

            OFDTreeViewItem myComputerItem = AddTVIAndReturnAddedItem(Environment.GetFolderPath(Environment.SpecialFolder.MyComputer), Environment.MachineName, @"/MaxSurvey.Agent.HalWpfControls;component/Images/Computer.png",desktopItem);
            SpecialListBoxCols.Add(myComputerItem);
            _defaultDesktopItemList.Add(myComputerItem);

            DriveInfo[] allDrives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in allDrives)     
               AddTVIAndReturnAddedItem(drive.RootDirectory.FullName, drive.Name, GetDriveIconString(drive.DriveType), myComputerItem);     
    
            OFDTreeViewItem myNetworkItem = AddTVIAndReturnAddedItem(Environment.GetFolderPath(Environment.SpecialFolder.NetworkShortcuts), "My Network Places", @"/MaxSurvey.Agent.HalWpfControls;component/Images/mynet.png",desktopItem);
            SpecialListBoxCols.Add(myNetworkItem);
            _defaultDesktopItemList.Add(myNetworkItem);

            OFDTreeViewItem myDocumentsItem = AddTVIAndReturnAddedItem(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Documents", @"/MaxSurvey.Agent.HalWpfControls;component/Images/MyDocumentTemp.png", desktopItem);
            SpecialListBoxCols.Add(myDocumentsItem);
            _defaultDesktopItemList.Add(myDocumentsItem);

            desktopItem.Children.Clear();
            AddSubFolders(desktopItem);

            _treeView.Items.Add(recentItems);
            _treeView.Items.Add(desktopItem);
            if (_initialdirectory != null && _initialdirectory != "")
            {
                DirectoryInfo di = GetInitialDirectoryInfo();
                if (di.Exists)
                {
                    OFDTreeViewItem initialItem = AddTVIAndReturnAddedItem(di.FullName, di.Name, @"/MaxSurvey.Agent.HalWpfControls;component/Images/FolderClosed.png", null);
                    _treeView.Items.Add(initialItem);
                    treeViewItemSelected(initialItem);
                }
            }
        }


        private void This_Loaded(object sender, RoutedEventArgs e)
        {
            setDefaults();
        }

        private void setDefaults() 
        {
            BuildInitialTreeView();
            if (_filterComboBox.Items.Count > 0)
            {
                _filterComboBox.SelectedItem = _filterComboBox.Items[0];
            }

            _comboBox.IsDropDownOpen = false;
        }

        private DirectoryInfo GetInitialDirectoryInfo() 
        {
            DirectoryInfo di = new DirectoryInfo(InitialDirectory);
            while (!di.Exists && (di.FullName.Contains("\\")))
            {
                InitialDirectory = di.FullName.Substring(0, di.FullName.LastIndexOf("\\"));
                di = new DirectoryInfo(InitialDirectory);
            }
            return di;
        }

        private void _listBox_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OFDTreeViewItem selectedListBoxItem = (OFDTreeViewItem)((ListBox)sender).SelectedItem;
            treeViewItemSelected(selectedListBoxItem);
            
        }

        private void treeViewItemSelected(OFDTreeViewItem selectedListBoxItem) 
        {

            //special case: the full path is empty when selected item is current computer folder. 
            //Initializing an instance of the DirectoryInfo with empty path throw an exception.
            if (selectedListBoxItem != null && selectedListBoxItem.Name == Environment.MachineName)
            {
                selectedListBoxItem.Parent.IsExpanded = true;
                selectedListBoxItem.IsSelected = true;
            }
            else
            {
                try
                {
                    DirectoryInfo di = new DirectoryInfo(selectedListBoxItem.FullPath);
                    if (di.Exists) //di.Extension == ""
                    {
                        //  add selected ListBox folder to treeview if treeview does not contain the selected item
                        if (selectedListBoxItem != null)
                        {
                            if (selectedListBoxItem.Parent != null)
                                selectedListBoxItem.Parent.IsExpanded = true;
                            selectedListBoxItem.IsSelected = true;
                            selectedListBoxItem.Children.Clear();
                            AddSubFolders(selectedListBoxItem);
                            AddFiles(selectedListBoxItem, _filterExts);
                            //_fileNames.Clear();
                        }

                        ListBoxCols.Clear();
                        foreach (OFDTreeViewItem item in _currentItem.Children)
                            ListBoxCols.Add(item);  
                    }
                    else
                    {
                        UpdateFileNameSelectionBoxDisplay(di);
                        okButton_Click(null, null);
                    }
                }
                catch (Exception ex)
                {
                }
            }
        }

        void _treeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {           
            _selectionBox.Items.Clear();
            ListBoxCols.Clear();
        
            _currentItem = (OFDTreeViewItem)((TreeView)sender).SelectedItem;
            _selectionBox.Items.Add(_currentItem);

            if (_currentItem != null)              
                _selectedItemList.Add(_currentItem);
         
            if (_selectedItemList.Count() > 1)
                _previousImgButton.IsEnabled = true;
            else
                _previousImgButton.IsEnabled = false;

             if (_currentItem.Parent != null)
                 _upFolderImgButton.IsEnabled = true;
             else
                 _upFolderImgButton.IsEnabled = false;

             //special case: the full path is empty when selected item is current computer folder. 
             //Initializing an instance of the DirectoryInfo with empty path throw an exception.
             if (_currentItem != null && _currentItem.Name == Environment.MachineName)
                 CurrentSelectedFileParentDirectory = _currentItem.FullPath;
             else 
             {
                 try
                 {
                     DirectoryInfo directoryInfo = new DirectoryInfo(_currentItem.FullPath);
                     if (directoryInfo.Exists)
                     {
                         CurrentSelectedFileParentDirectory = _currentItem.FullPath;
                         if (_currentItem.Children.Count == 0)
                         {
                             AddSubFolders(_currentItem);
                             AddFiles(_currentItem, _filterExts);
                         }
                     }
                     else
                         UpdateFileNameSelectionBoxDisplay(new DirectoryInfo(_currentItem.FullPath));
                 }
                 catch
                 {
                 }
             }

            foreach (OFDTreeViewItem item in _currentItem.Children)
                ListBoxCols.Add(item);         
        }
       
        private void _previousImgButton_Click(object sender, EventArgs e)
        {
            _selectedItemList.RemoveAt(_selectedItemList.Count - 1);
            if (_selectedItemList.Last() != null)
            {
                OFDTreeViewItem previous = _selectedItemList.Last();
                _selectedItemList.RemoveAt(_selectedItemList.Count - 1);
                previous.IsSelected = true;
            }
        }

        private void _upFolderImgButton_Click(object sender, EventArgs e)
        {
            if (_currentItem.Parent != null)
                _currentItem.Parent.IsSelected = true;
        } 

        private void okButton_Click(object sender, EventArgs e)
        {
            if (_multiselect)
            {
                FileNames.Clear();
                foreach (OFDTreeViewItem ofdTVI in _listBox.SelectedItems)
                {
                    if (ofdTVI.Name != null)
                    {
                        if (!FileNames.Contains(ofdTVI.FullPath))
                        {
                            DirectoryInfo di = new DirectoryInfo(ofdTVI.FullPath);
                            if (di.Extension != "")
                            {
                                FileNames.Add(ofdTVI.FullPath);
                            }
                        }
                    }
                }
                
                if (FileNames.Count > 0)
                    DialogResult = true;
                
                Close();
            }
            else 
            {
                string fullPath;
                if (!_fileNameComboBox.Text.Contains('\\'))
                    fullPath = CurrentSelectedFileParentDirectory + "\\" + _fileNameComboBox.Text;
                else
                    fullPath = _fileNameComboBox.Text;

                fullPath = Path.GetFullPath(fullPath);
                string allowedRoot = Path.GetFullPath(CurrentSelectedFileParentDirectory);
                if (!fullPath.StartsWith(allowedRoot, StringComparison.OrdinalIgnoreCase))
                {
                    HalMessageBox.Show(this.Title, "Invalid file path. Path traversal is not allowed.", HalMessageBoxButtons.OK, HalMessageBoxImage.Alert);
                    return;
                }

                if (File.Exists(fullPath))
                {
                    SelectedFileName = _fileNameComboBox.Text;
                    SelectedFullPath = fullPath;
                    FileComboBoxList.Add(SelectedFullPath);
                    DialogResult = true;
                    Close();
                }
                else
                    HalMessageBox.Show(this.Title, "File not found. Please verify the correct file name was given", HalMessageBoxButtons.OK, HalMessageBoxImage.Alert);
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = false;
            SelectedFileName = "";
            SelectedFullPath = "";
            Close();
        }


        private void _filterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedFilterLabel = ((ComboBox)sender).SelectedItem.ToString();
            string selectedExt = _filterList[selectedFilterLabel].Replace("*", "");
            ListBoxCols.Clear();

            if (_currentItem.Children != null)
            {
                _currentItem.Children.Clear();
                AddSubFolders(_currentItem);
                _filterExts = selectedExt.Split(';');
                AddFiles(_currentItem, _filterExts);

                foreach (OFDTreeViewItem item in _currentItem.Children)
                    ListBoxCols.Add(item);   
            }

        }

        private void _specialFolderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _listBox_PreviewMouseDoubleClick(sender, null);
        }  
  
        private void _listBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OFDTreeViewItem selectedListBoxItem = (OFDTreeViewItem)((ListBox)sender).SelectedItem;
            if (selectedListBoxItem == null)
            {
                return;
            }
            try
            {
                if (_multiselect)
                {
                    FileNames.Clear();
                    foreach (OFDTreeViewItem selOFDTvi in _listBox.SelectedItems)
                    {
                        if (!FileNames.Contains(selOFDTvi.Name))
                        {
                            DirectoryInfo di = new DirectoryInfo(selOFDTvi.FullPath);
                            if (di.Extension != "")
                            {
                                FileNames.Add(selOFDTvi.Name);
                            }
                        }
                    }

                    StringBuilder selectedFiles = new StringBuilder();
                    foreach (string filename in FileNames)
                    {
                        selectedFiles.Append("\"");
                        selectedFiles.Append(filename);
                        selectedFiles.Append("\"");
                    }

                    _fileNameComboBox.Text = selectedFiles.ToString();
                }
                else
                {
                    DirectoryInfo di = new DirectoryInfo(selectedListBoxItem.FullPath);
                    if (di.Extension != "")
                    {

                        UpdateFileNameSelectionBoxDisplay(di);
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
       
        private void _selectionBox_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            _comboBox.IsDropDownOpen = false;
        }

        private OFDTreeViewItem AddTVIAndReturnAddedItem(string tvItemPath, string name, string image, OFDTreeViewItem parent)
        {
            OFDTreeViewItem item = new OFDTreeViewItem(name, tvItemPath, GetImageSource(image));

            if (parent != null)
            {
                item.Parent = parent;
                parent.Children.Add(item);
            }

            return item;
        }

        private void UpdateFileNameSelectionBoxDisplay(DirectoryInfo di)
        {
            CurrentSelectedFileParentDirectory = di.Parent.FullName;               
            _fileNameComboBox.Text = di.Name;       
        }

        private void AddFiles(OFDTreeViewItem parentItem, string[] extensions)
        {
            string[] files = Directory.GetFiles(parentItem.FullPath);
           
            foreach (string filePath in files)
            {
                FileInfo fi = new FileInfo(filePath);
                if (extensions.Count() >0)
                {
                    if (extensions.Contains(".") || extensions.Contains(fi.Extension, StringComparer.OrdinalIgnoreCase))
                    {
                        FileToImageIconConverter fileToImageIcon = new FileToImageIconConverter(fi.FullName);
                        OFDTreeViewItem fileItem = new OFDTreeViewItem(fi.Name, fi.FullName, fileToImageIcon.Icon);

                        fileItem.Parent = parentItem;
                        parentItem.Children.Add(fileItem);
                    }
                }
            }
        }

        private void AddSubFolders(OFDTreeViewItem parentItem)
        {
            DirectoryInfo folder = new DirectoryInfo(parentItem.FullPath);

            if (folder.Exists)
            {

                if (parentItem.FullPath == Environment.GetFolderPath(Environment.SpecialFolder.Desktop)) //folder.Name == "Desktop" && 
                { 
                //add defaultlist
                    foreach (OFDTreeViewItem ofdTreeViewItem in _defaultDesktopItemList) 
                    {
                        ofdTreeViewItem.Parent = parentItem;
                        parentItem.Children.Add(ofdTreeViewItem);
                    }
                }

                string[] Folders = Directory.GetDirectories(parentItem.FullPath);

                foreach (string FolderName in Folders)
                {
                    FileInfo fi = new FileInfo(FolderName);
                    OFDTreeViewItem folderItem = new OFDTreeViewItem(fi.Name, fi.FullName, GetImageSource(@"/MaxSurvey.Agent.HalWpfControls;component/Images/FolderClosed.png"));
                    folderItem.Parent = parentItem;
                    parentItem.Children.Add(folderItem);
                }
            }
        }

        private string GetDriveIconString(DriveType driveType)
        {
            string driveIconString = "";
            switch (driveType)
            {
                case DriveType.Network:
                    driveIconString = @"/MaxSurvey.Agent.HalWpfControls;component/Images/NetWork_Drive.png";
                    break;
                case DriveType.CDRom:
                    driveIconString = @"/MaxSurvey.Agent.HalWpfControls;component/Images/CD_Drive.png";
                    break;
                default:
                    driveIconString = @"/MaxSurvey.Agent.HalWpfControls;component/Images/Hard_Drive.png";
                    break;

            }
            return driveIconString;
        }

        private ImageSource GetImageSource(string iconStr)
        {
            Uri imageUri = SperryUtils.ConstructUri(iconStr, UriKind.RelativeOrAbsolute);
            return new BitmapImage(imageUri);
        }

        public class FileToImageIconConverter
        {
            private string filePath;
            public string FilePath { get { return filePath; } }

            private System.Windows.Media.ImageSource icon;
            public System.Windows.Media.ImageSource Icon
            {
                get
                {
                    if (icon == null)
                    {
                        using (System.Drawing.Icon sysicon = System.Drawing.Icon.ExtractAssociatedIcon(FilePath))
                        {

                            icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(

                                    sysicon.Handle,

                                    System.Windows.Int32Rect.Empty,

                                    System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());

                        }

                    }

                    return icon;

                }

            }


            public FileToImageIconConverter(string filePath)
            {
                this.filePath = filePath;
            }

        }

        public class OFDTreeViewItem : DependencyObject
        {
            public ObservableCollection<OFDTreeViewItem> _children;
            public ObservableCollection<OFDTreeViewItem> Children { get { return _children; } set { _children = value; } }

            private OFDTreeViewItem _parent = null;
            public OFDTreeViewItem Parent { get { return _parent; } set { _parent = value; } }

            private string _fullPath;
            public string FullPath
            {
                get { return _fullPath; }
                set { _fullPath = value; }
            }

            private string _name;
            public string Name
            {
                get { return _name; }
                set { _name = value; }
            }

            private ImageSource _iconImageSource;
            public ImageSource IconImageSource
            {
                get { return _iconImageSource; }
                set { _iconImageSource = value; }
            }

            public static readonly DependencyProperty IsSelectedProperty
            = DependencyProperty.Register("IsSelected", typeof(Boolean), typeof(OFDTreeViewItem), new FrameworkPropertyMetadata(false));

            public Boolean IsSelected
            {
                get { return (Boolean)GetValue(IsSelectedProperty); }
                set { SetValue(IsSelectedProperty, value); }
            }

            public static readonly DependencyProperty IsExpandedProperty
            = DependencyProperty.Register("IsExpanded", typeof(Boolean), typeof(OFDTreeViewItem), new FrameworkPropertyMetadata(false));

            public Boolean IsExpanded
            {
                get { return (Boolean)GetValue(IsExpandedProperty); }
                set { SetValue(IsExpandedProperty, value); }
            }

            public OFDTreeViewItem() { }
            public OFDTreeViewItem(string name, string fullPath, ImageSource iconImageSource)
            {
                _name = name;
                _fullPath = fullPath;
                _iconImageSource = iconImageSource;
                Children = new ObservableCollection<OFDTreeViewItem>();
            }
        
        }



    }
}
