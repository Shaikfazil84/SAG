using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using MaxSurvey.Client.Infrastructure.Extensions;
using MaxSurvey.Core.Infrastructure.Extensions;

namespace Sperry.TempMgr.App.Views
{
   
    // Interaction logic for TemplateDetailView.xaml
    
    [Export(typeof(ITemplateDetailView)), PartCreationPolicy(CreationPolicy.NonShared)]
    
    public partial class TemplateDetailView : Window, ITemplateDetailView
    {
        public TemplateDetailView()
        {
            InitializeComponent();
            //Debug.WriteLine($"[VIEW CREATED] Hash: {this.GetHashCode()} at {DateTime.Now:HH:mm:ss.fff}");
        }       
        public void ShowPopup()
        {
            //this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.ShowDialogWithParent();
        }
    }
}