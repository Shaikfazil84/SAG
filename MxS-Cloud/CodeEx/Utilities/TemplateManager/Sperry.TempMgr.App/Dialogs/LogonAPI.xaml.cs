using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Sperry.TempMgr.App.Dialogs
{
    [Export("Sperry.TempMgr.App.Dialogs.LogonAPI")]
    public partial class LogonAPI : Window
    {
        private LogonViewModelAPI _model;

        [ImportingConstructor]
        public LogonAPI(LogonViewModelAPI viewModel)
        {
            this.DataContext = viewModel;
            InitializeComponent();
        }
    }
}
