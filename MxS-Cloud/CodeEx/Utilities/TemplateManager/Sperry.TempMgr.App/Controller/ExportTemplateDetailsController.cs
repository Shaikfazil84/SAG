using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using MaxSurvey.Client.Common.Interfaces.Template;
using MaxSurvey.Client.Common.Models;
using MaxSurvey.Client.Infrastructure;
using MaxSurvey.Client.Infrastructure.Command;
using Sperry.TempMgr.App.ViewModels;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Interfaces;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.Utilities;

using IFileDialogService = MaxSurvey.Core.Common.Interfaces.IFileDialogService;
using Sperry.TempMgr.App.Interfaces.Services;
using Sperry.TempMgr.App.TemplateConstants;


namespace Sperry.TempMgr.App.Controller
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]
    internal class ExportTemplateDetailsController : IExpImpTemplateDetailsManager
    {
        private readonly IExportImportTemplateLocalListManager _templateManager;
        private readonly IMessageService _messageService;
        internal ExportTemplateDetailsViewModel ViewModel { get; set; }
        private readonly IFileDialogService _fileDialogService;

        public bool IsNewTemplateMode { get; set; }
        public ColumnOptions DefaultColumnOptions { get; set; }
        public ExportTemplateConfiguration Result { get; set; }
        public Guid WellId { get; set; }

        // Column option sets swapped by the "IFS Template" checkbox: the standard corrected-survey
        // columns provided by the list controller, and the IFS-specific export columns.
        private ColumnOptions _normalColumnOptions;
        private ColumnOptions _ifsColumnOptions;

        public string RigTimeZone
        {
            set { ViewModel.RigTimeZone = value; }
        }

       internal Window CurrentWindow { get; set; }

        [ImportingConstructor]
        public ExportTemplateDetailsController(ExportTemplateDetailsViewModel viewModel, 
                                               IExportImportTemplateLocalListManager templateManager,
                                                IMessageService messageService, 
                                                IFileDialogService fileDialogService)
        {
            ViewModel = viewModel;
            _templateManager = templateManager;
            _messageService = messageService;
            _fileDialogService = fileDialogService;
            CurrentWindow = ViewModel.View as Window;
            IniCommand();
        }

        //Please compare the code before (now commented) and the new code. by creating a new method CreateAutoCommand we have eliminated so much duplicate code. Also note how readable the code has become
        // - Karthik 12222014
        private void IniCommand()
        {
            ViewModel.RemoveCommand = CreateAutoCommand(RemoveSelectedItems, CanExecuteAddRemoveMoveCommand);
            ViewModel.SelectCommand = CreateAutoCommand(AddSelectedItems, CanExecuteAddRemoveMoveCommand);
            ViewModel.MoveLowerCommand = CreateAutoCommand(MoveLowerForSelectedItems, CanExecuteAddRemoveMoveCommand);
            ViewModel.MoveUpperCommand = CreateAutoCommand(MoveUpperForSelectedItems, CanExecuteAddRemoveMoveCommand);
            ViewModel.ResetCommand = new AutoCommand(ResetToDefault);
            ViewModel.BrowseCommand = new AutoCommand(BrowseExportFolder);
            ViewModel.ToggleIfsTemplateCommand = new AutoCommand(ToggleIfsTemplate);
            ViewModel.SaveCommand = new AutoCommand(() => SaveTemplate(true),()=> CanSaveTemplate());
        }

        // Swaps the available column pool between the standard and IFS column sets when the
        // "IFS Template" checkbox is toggled, pruning any selected columns no longer valid.
        internal void ToggleIfsTemplate()
        {
            SafeInvoke(() =>
            {
                DefaultColumnOptions = ViewModel.IsIfsTemplate ? _ifsColumnOptions : _normalColumnOptions;
                var validVariables = new HashSet<string>(DefaultColumnOptions.Select(o => o.Variable));
                var prunedSelected = ViewModel.SelectedItems.Where(s => validVariables.Contains(s.Variable)).ToList();
                ViewModel.SelectedItems = prunedSelected;
                var items = ExportTemplateConfiguration.ConverToList(ViewModel.Item.TemplateContent);
                ViewModel.AvaibleItems = UpdateAvailableItems(items);
            });
        }

        private ICommand CreateAutoCommand(Action<ICollection<object>> action, Func<ICollection<object>, bool> function)
        {
            return new AutoCommand<ICollection<object>>(action, function);
        }

        internal void BrowseExportFolder()
        {
            var originalFolder = ViewModel.Item.OutputFolder;
            var folder = _fileDialogService.ShowFolderDialog(originalFolder);
            if (!string.IsNullOrEmpty(folder))
            {
                ViewModel.Item.OutputFolder = folder;
            }
        }

        internal void MoveUpperForSelectedItems(ICollection<object> obj)
        {
            MoveForSelectedItems(obj);
        }

        internal void MoveLowerForSelectedItems(ICollection<object> obj)
        {
            MoveForSelectedItems(obj, false);
        }

        //This code does way too many things, please refactor this - Karthik 12222014
        private void MoveForSelectedItems(IEnumerable<object> obj, bool isUp = true)
        {
            SafeInvoke(() =>
            {
                var allItems = ViewModel.SelectedItems.ToList();
                var selectedItems = BuildSelectedItemsByOrder(obj, allItems);
                int position;
                if (!CheckCanMoved(allItems, selectedItems, isUp, out position)) return;
                position = RemoveSelectedItemsFromList(isUp, allItems, selectedItems, position);
                UpdateSelectedItemsByPosition(allItems, selectedItems, position);
            });
        }

        private void UpdateSelectedItemsByPosition(List<ColumnItem> allItems, List<ColumnItem> selectedItems, int index)
        {
            selectedItems.Reverse();
            selectedItems.ForEach(x => allItems.Insert(index, x));
            ViewModel.SelectedItems = allItems;
        }

        private int RemoveSelectedItemsFromList(bool isUp, List<ColumnItem> allItems, List<ColumnItem> selectedItems,
            int index)
        {
            var indexItem = SaveSelectedPosition(index, allItems);
            selectedItems.ForEach(x => allItems.Remove(x));
            index = LoadSelectedPosition(isUp, index, indexItem, allItems);
            return index;
        }

        private bool CheckCanMoved(List<ColumnItem> allItems, List<ColumnItem> selectedItems,
            bool isUp, out int index)
        {
            index = allItems.IndexOf(isUp
                ? selectedItems[0]
                : selectedItems[selectedItems.Count - 1]);
            if (isUp && index <= 0) return false;
            if (!isUp && index >= allItems.Count - 1) return false;
            index = isUp ? index - 1 : index + 1;
            return true;
        }

        private List<ColumnItem> BuildSelectedItemsByOrder(IEnumerable<object> obj, List<ColumnItem> allItems)
        {
            var selectedItems = obj.OfType<ColumnItem>().ToList();
            selectedItems = EnsureItemOrder(selectedItems, allItems);
            return selectedItems;
        }

        private List<ColumnItem> EnsureItemOrder(IEnumerable<ColumnItem> selectedItems, List<ColumnItem> allItems)
        {
            var result = (from item in
                (from item in selectedItems select new { Order = allItems.IndexOf(item), Item = item })
                          orderby item.Order
                          select item.Item).ToList();
            return result;
        }

        private int LoadSelectedPosition(bool isUp, int index, ColumnItem indexItem, List<ColumnItem> selectedItems)
        {
            if (!isUp)
            {
                index = indexItem != null ? selectedItems.IndexOf(indexItem) + 1 : selectedItems.Count;
            }
            return index;
        }

        private ColumnItem SaveSelectedPosition(int index, List<ColumnItem> selectedItems)
        {
            ColumnItem indexItem = null;
            if (index <= selectedItems.Count - 1)
            {
                indexItem = selectedItems[index];
            }
            return indexItem;
        }

        internal void AddSelectedItems(ICollection<object> selected)
        {
            UpdateSelectedItems(selected);
        }

        internal void RemoveSelectedItems(ICollection<object> selected)
        {
            UpdateSelectedItems(selected, false);
        }

        private void UpdateSelectedItems(IEnumerable<object> selected, bool isAdded = true)
        {
            UpdateViewModelSelectedItems(selected.OfType<ColumnItem>().OrderBy(o => o.FriendlyName).ToList(), isAdded);
            var items = ExportTemplateConfiguration.ConverToList(ViewModel.Item.TemplateContent);
            ViewModel.AvaibleItems = UpdateAvailableItems(items);
        }

        private void UpdateViewModelSelectedItems(List<ColumnItem> items, bool isAdded = true)
        {
            var selectedItems = ViewModel.SelectedItems.ToList();
            if (isAdded)
            {
                selectedItems.AddRange(items);
            }
            else
            {
                items.ForEach(x => selectedItems.Remove(x));
            }
            ViewModel.SelectedItems = selectedItems;
        }

        private bool CanExecuteAddRemoveMoveCommand(ICollection<object> arg)
        {
            return arg != null && arg.Count > 0;
        }

        internal void ResetToDefault()
        {
            SetViewModelProperties(ViewModel.OriginalItem);
        }

        public void ShowDetail(Well currentWell, TemplateConfigurationBase item)
        {
            ExportTemplateConfiguration exportItem = item as ExportTemplateConfiguration;
            SafeInvoke(() =>
            {
                _normalColumnOptions = DefaultColumnOptions;
                if (_ifsColumnOptions == null)
                {
                    _ifsColumnOptions = IfsTemplateColumns.BuildExportColumnOptions();
                }
                exportItem = CreateDefaultItem(exportItem);
                SetViewModelProperties(exportItem);
                ViewModel.Show();
            });
        }
        private void SetViewModelProperties(ExportTemplateConfiguration exportItem)
        {
            ViewModel.WindowTitle = IsNewTemplateMode ? "Create a Template" : "Edit a Template";
            ViewModel.Item = exportItem;
            ViewModel.OriginalItem = DataModelHelper.DeepClone(exportItem);
            var items = ExportTemplateConfiguration.ConverToList(exportItem.TemplateContent);

            // Auto-detect an IFS export template by its column keys and switch to the IFS column pool.
            bool isIfs = IfsTemplateColumns.IsIfsExportContent(items);
            ViewModel.IsIfsTemplate = isIfs;
            DefaultColumnOptions = isIfs ? _ifsColumnOptions : _normalColumnOptions;

            var availableItems = UpdateAvailableItems(items);
            var selectedItems = new List<ColumnItem>();

            if (DefaultColumnOptions?.Any() == true)
            {
                foreach (var o in items)
                {
                    var option = DefaultColumnOptions.FirstOrDefault(x => x.Variable == o);
                    selectedItems.Add(new ColumnItem
                    {
                        FriendlyName = option?.FriendlyName ?? $"[Unknown: {o}]",
                        Variable = o
                    });
                }
            }
            else
            {
                Console.WriteLine("SetViewModelProperties()::Skipped selectedItems mapping due to empty DefaultColumnOptions");
            }
            ViewModel.SelectedItems = selectedItems;
            ViewModel.AvaibleItems = availableItems;
        }

        private ExportTemplateConfiguration CreateDefaultItem(ExportTemplateConfiguration item)
        {
            if (item == null)
            {
                Console.WriteLine("CreateDefaultItem()::Null item, creating a new item::");
                item = ExportTemplateConfiguration.Create();
                item.WellId = WellId;
                item.OutputFolder = Global.DefaultExportPath;
            }
            else
            {
                item = DataModelHelper.DeepClone(item);
                //Console.WriteLine("CreateDefaultItem()::Deeply cloned item::" + item);
            }
            //Console.WriteLine("CreateDefaultItem()::Item to be returned::" + item);
            return item;
        }



        private List<ColumnItem> UpdateAvailableItems(string[] items)
        {
            if (DefaultColumnOptions == null)
            {
                Console.WriteLine("[WARNING] DefaultColumnOptions is null — returning empty available item list.");
                return new List<ColumnItem>();
            }

            if (items == null)
            {
                Console.WriteLine("[WARNING] 'items' parameter is null — treating as empty array.");
                items = Array.Empty<string>();
            }

            var result = DefaultColumnOptions
                .Where(o => !items.Contains(o.Variable))
                .OrderBy(o => o.FriendlyName)
                .ToList();

            return result ?? new List<ColumnItem>();
        }

        internal void SafeInvoke(Action action)
        {
            this.SafeInvoke(action, _messageService, CurrentWindow);
        }

        internal bool CanSaveTemplate()
        {
            if (ViewModel.Item != null)
            {
                return !string.IsNullOrEmpty(ViewModel.Item.TemplateName) &&
                  !string.IsNullOrEmpty(ViewModel.Item.TemplateContent);
            }
            return false;

        }

        internal void SaveTemplate(bool isClosed = false)
        {
            SafeInvoke(() =>
            {
                string errorMessage = "";
                if (!_templateManager.IsValidTemplateName(ViewModel.Item.TemplateName, ref errorMessage))
                {
                    _messageService.Show(errorMessage, MessageType.Warning);
                    ViewModel.Item.TemplateName = string.Empty;
                    return;
                }

                if (_templateManager.IsTemplateNameExists(ViewModel.Item.TemplateName, TemplateType.Export))
                {
                    if (_templateManager.IsTemplateNameSameAsDefaultTemplateName(ViewModel.Item.TemplateName, TemplateType.Export))
                    {
                        errorMessage = "The template name is same as default template name. Please change the template name and try again.";
                        //_messageService.Show(errorMessage, ImpExpConstants.DefaultTitle);
                        CustomMessageBoxHelper.ShowError(errorMessage);
                        return;
                    }

                    else if (!CustomMessageBoxHelper.Confirm("The template name already exist. \nDo you want to overwrite?"))
                    {
                        ViewModel.Item.TemplateName = string.Empty;
                        return;
                    }

                    /*else if (_messageService.Confirm("The template name already exist. \nDo you want to overwrite?", ImpExpConstants.DefaultTitle) != MessageBoxResult.Yes)
                    {
                        ViewModel.Item.TemplateName = string.Empty;
                        return;
                    }*/
                }

                ViewModel.Item.IsDefault = false;
                ViewModel.Item.IsActive = true;
                var result = _templateManager.SaveTemplate(ViewModel.Item, TemplateType.Export);
                if (!CheckUpdateResult(result))
                    return;
                ViewModel.Item.Id = result.TemplateId;
                if (IsNewTemplateMode)
                    IsNewTemplateMode = false;
                if (isClosed)
                    ViewModel.Close();
            });
        }

        private bool CheckUpdateResult(TemplateConfigurationResponse result)
        {
            if (!result.Succeeded)
            {
                _messageService.Show(result.errMsg, MessageType.Error);
                return false;
            }
            return true;
        }
    }
}
