using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows.Input;
using MaxSurvey.Client.Common.Models;
using Microsoft.Practices.Prism.ViewModel;
using Sperry.TempMgr.App.Views;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;

namespace Sperry.TempMgr.App.ViewModels
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]

    internal class ExportTemplateDetailsViewModel : NotificationObjectExtended
    {
        private readonly ITemplateDetailView _view;
        internal object View { get; private set; }

        [ImportingConstructor]
        public ExportTemplateDetailsViewModel(ITemplateDetailView view)
        {
            _view = view;
            _view.DataContext = this;
            View = _view;
        }

        public void Show()
        {
            _view.ShowPopup();
        }

        public void Close()
        {
            _view.Close();
        }

        public ICommand SaveCommand { get; set; }

        public ICommand RemoveCommand { get; set; }
        public ICommand SelectCommand { get; set; }
        public ICommand ResetCommand { get; set; }
        public ICommand MoveUpperCommand { get; set; }
        public ICommand MoveLowerCommand { get; set; }
        public ICommand BrowseCommand { get; set; }
        public ICommand ToggleIfsTemplateCommand { get; set; }

        public ExportTemplateConfiguration OriginalItem { get; set; }
        public string WindowTitle { get; set; }
        public string RigTimeZone { get; set; }

        private bool _isIfsTemplate;

        public bool IsIfsTemplate
        {
            get { return _isIfsTemplate; }
            set
            {
                if (_isIfsTemplate != value)
                {
                    _isIfsTemplate = value;
                    RaisePropertyChanged(() => this.IsIfsTemplate);
                }
            }
        }

        private ExportTemplateConfiguration _item;

        public ExportTemplateConfiguration Item
        {
            get { return _item; }
            set
            {
                if (_item != value)
                {
                    _item = value;
                    RaisePropertyChanged(() => this.Item);
                }
            }
        }

        private List<ColumnItem> _avaibleItems;

        public List<ColumnItem> AvaibleItems
        {
            get { return _avaibleItems; }
            set
            {
                if (_avaibleItems != value)
                {
                    _avaibleItems = value;
                    RaisePropertyChanged(() => this.AvaibleItems);
                }
            }
        }

        private List<ColumnItem> _currentAvaibleItems;

        public List<ColumnItem> CurrentAvaibleItems
        {
            get { return _currentAvaibleItems; }
            set
            {
                if (_currentAvaibleItems != value)
                {
                    _currentAvaibleItems = value;
                    RaisePropertyChanged(() => this.CurrentAvaibleItems);
                }
            }
        }

        private List<ColumnItem> _selectedItems;

        public List<ColumnItem> SelectedItems
        {
            get { return _selectedItems; }
            set
            {
                if (_selectedItems != value)
                {
                    _selectedItems = value;
                    SyncTemplateContent();
                    RaisePropertyChanged(() => this.SelectedItems);
                }
            }
        }

        private void SyncTemplateContent()
        {
            Item.TemplateContent =
                ExportTemplateConfiguration.ConverToString(
                    (from item in _selectedItems select item.Variable).ToArray());

            Item.ColumnWidths =
                ExportTemplateConfiguration.ConverToString(
                   (from item in _selectedItems select item.ColumnWidth.ToString()).ToArray());
        }

        private List<ColumnItem> _currentSelectedItems;

        public List<ColumnItem> CurrentSelectedItems
        {
            get { return _currentSelectedItems; }
            set
            {
                if (_currentSelectedItems != value)
                {
                    _currentSelectedItems = value;
                    RaisePropertyChanged(() => this.CurrentSelectedItems);
                }
            }
        }

        //private List<int> _currentSelectedItemsIndex;
        //public List<int> CurrentSelectedItemsIndex
        //{
        //    get
        //    {
        //        return _currentSelectedItemsIndex;
        //    }
        //    set
        //    {
        //        if (_currentSelectedItemsIndex != value)
        //        {
        //            _currentSelectedItemsIndex = value;
        //            RaisePropertyChanged(() => this.CurrentSelectedItemsIndex);
        //        }
        //    }
        //}

        //private List<int> _currentAvaibleItemsIndex;
        //public List<int> CurrentAvaibleItemsIndex
        //{
        //    get
        //    {
        //        return _currentAvaibleItemsIndex;
        //    }
        //    set
        //    {
        //        if (_currentAvaibleItemsIndex != value)
        //        {
        //            _currentAvaibleItemsIndex = value;
        //            RaisePropertyChanged(() => this.CurrentAvaibleItemsIndex);
        //        }
        //    }
        //}
    }
}
