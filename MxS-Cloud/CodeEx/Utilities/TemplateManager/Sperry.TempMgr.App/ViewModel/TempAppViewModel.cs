using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Windows.Input;
using Microsoft.Practices.Prism.ViewModel;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Common.Enums;
using System;
using MaxSurvey.Client.Common.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Client.Infrastructure.Constants;
using MaxSurvey.Client.Infrastructure;
using Sperry.TempMgr.App.Views;
using System.Windows.Forms;


namespace Sperry.TempMgr.App.ViewModel
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]
    public class TempAppViewModel : NotificationObjectExtended
    {
        private readonly ITempAppView _view;
        public ICommand ExportTemplateManagerCommand { get; set; }
        public ICommand ImportTemplateManagerCommand { get; set; }

        internal object View { get; private set; }

        [ImportingConstructor]
        public TempAppViewModel(ITempAppView view)
        {
            //System.Diagnostics.Debug.WriteLine("TempAppViewModel Constructor Invoked");
            _view = view ?? throw new ArgumentNullException(nameof(view));
            //Console.WriteLine($"[TempAppViewModel CREATED] Hash: {this.GetHashCode()}");
            _view.DataContext = this;
            View = _view;
        }
        public void Show()
        {
            _view.ShowPopup();
        }
    }
}
