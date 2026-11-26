using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MaxSurvey.Client.Infrastructure.Extensions;
using MaxSurvey.Core.Common.Constants;
using Sperry.TempMgr.App.ViewModels;
using MaxSurvey.Core.Infrastructure.Extensions;

namespace Sperry.TempMgr.App.Views

{
    
    // Interaction logic for ImportTemplateManagerView.xaml    
    [Export(typeof(IImportTemplateDetailView)), PartCreationPolicy(CreationPolicy.NonShared)]
    public partial class ImportTemplateDetailView : Window, IImportTemplateDetailView
    {
        public ImportTemplateDetailView()
        {
            InitializeComponent();
        }

        public void ShowPopup()
        {
            this.ShowDialogWithParent();
        }

        private void HalWPFGrid_AutoGeneratingColumn(object sender,
            Microsoft.Windows.Controls.DataGridAutoGeneratingColumnEventArgs e)
        {
            if ((string) e.Column.Header == TemplateConstant.SerialNumberColumn)
            {
                e.Cancel = true;
            }
        }

        private void StrRow_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char ch in e.Text)

                if (!Char.IsDigit(ch))
                    e.Handled = true;
        }

        private void RoutedEventHandler_AutoTextChanged(object sender, RoutedEventArgs args)
        {
            if (DataContext is ImportTemplateDetailsViewModel)
            {
                ((ImportTemplateDetailsViewModel) DataContext).SearchPatternChangedCommand.Execute(sender);
            }
        }

        //This is a hack to get the proper tab selected.
        private void VariableMappingTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is TabControl)
            {
                TabControl tabControl = (TabControl) sender;
                FocusManager.SetFocusedElement(this,
                    tabControl.ItemContainerGenerator.ContainerFromIndex(tabControl.SelectedIndex) as IInputElement);
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
        }

        public string HelpTopic
        {
            get { return "8000"; }
        }

    }
}
