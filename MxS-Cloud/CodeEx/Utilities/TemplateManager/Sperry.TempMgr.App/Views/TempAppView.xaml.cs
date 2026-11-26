using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.ComponentModel.Composition;
using System.Diagnostics;

using MaxSurvey.Client.Infrastructure.Extensions;
using MaxSurvey.Core.Infrastructure.Extensions;

namespace Sperry.TempMgr.App.Views
{
    [Export(typeof(ITempAppView))]
    [PartCreationPolicy(CreationPolicy.NonShared)]
    public partial class TempAppView : Window, ITempAppView
    {
        public TempAppView()
        {
            InitializeComponent();
            //Debug.WriteLine("Template Application View loaded.");
            //this.DataContext = null; // ← optional, clarity only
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
            this.ShowDialog(); // or Show() based on your preference
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Button clicked!");
        }

        /*protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            // This will terminate only the current running process
            Process.GetCurrentProcess().Kill();
        }*/

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            // Graceful shutdown
            if (Application.Current != null)
            {
                Application.Current.Shutdown(); // ✅ safe, respects OnExit()
            }
        }

    }
}
