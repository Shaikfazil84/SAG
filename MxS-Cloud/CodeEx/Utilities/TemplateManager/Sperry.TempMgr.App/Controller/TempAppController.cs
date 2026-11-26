using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Infrastructure.Models.Template;
using Microsoft.Practices.ServiceLocation;
using Sperry.TempMgr.App.Interfaces;
using Sperry.TempMgr.App.Interfaces.Services;
using Sperry.TempMgr.App.ViewModel;
using Sperry.TempMgr.App.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Primitives;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaxSurvey.Client.Infrastructure.Command;
using MaxSurvey.Core.RulesEngine.Interfaces;
using System.ComponentModel.Composition;

namespace Sperry.TempMgr.App.Controller
{
    [Export(typeof(ITempAppMgr)), PartCreationPolicy(CreationPolicy.NonShared)]
    public class TempAppController : ITempAppMgr
    {
        public TempAppViewModel ViewModel { get; private set; }
        internal bool Result { get; set; }

        [ImportingConstructor]
        public TempAppController(TempAppViewModel viewModel) 
        {
           
            this.ViewModel = viewModel;
            //Console.WriteLine("TempAppController()::TempApp Controller instance created::");
            IniCommand();
        }

        private void IniCommand()
        {
            ViewModel.ImportTemplateManagerCommand = new AutoCommand(ImportTempForward);
            ViewModel.ExportTemplateManagerCommand = new AutoCommand(ExportTempForward);
        }

        internal void ImportTempForward()
        {
            IExpImpTemplateManager listController = CreateListController();
            listController.Show(TemplateType.Import);
            //this.ListController.Show(TemplateType.Import);
        }

        internal void ExportTempForward()
        {
            IExpImpTemplateManager listController = CreateListController();
            listController.Show(TemplateType.Export);
        }

        private IExpImpTemplateManager CreateListController()
        {
            IExpImpTemplateManager templateListController;
            templateListController = ServiceLocator.Current.GetInstance<IExpImpTemplateManager>();
            //Console.WriteLine("CreateListController()::ListController details: " + templateListController.ToString());
            return templateListController;
        }

       public bool Show()
        {
            ViewModel.Show();
            return Result;
        }

       
    }
}
