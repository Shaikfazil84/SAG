using System.Windows;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System;
using MaxSurvey.Client.Infrastructure.Extensions;
using MaxSurvey.Core.Infrastructure.Extensions;


namespace Sperry.TempMgr.App.Views
{
    [Export(typeof(ITemplateListView))]
    [PartCreationPolicy(CreationPolicy.NonShared)]
    public partial class TemplateListView : Window, ITemplateListView
    {
        public TemplateListView()
        {
            InitializeComponent();
            //Debug.WriteLine("TemplateListView loaded.");
            //Debug.WriteLine($"[VIEW CREATED] Hash: {this.GetHashCode()} at {DateTime.Now:HH:mm:ss.fff}");
            //Debug.WriteLine($"[VIEW DataContext] Is: {this.DataContext?.GetType().FullName ?? "NULL"}");
        }

        public void SetViewModel(object viewModel)
        {
            this.DataContext = viewModel;
            //Debug.WriteLine($"[VIEW DataContext] Set to: {viewModel?.GetType().Name}");
        }

        public void ShowPopup()
        {
            this.ShowDialog(); 
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Button clicked!");
        }

    }
}
