using System;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Registration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Practices.Prism.MefExtensions;
using Microsoft.Practices.Prism.Regions;
using Microsoft.Practices.ServiceLocation;
using Hal.Core.Presentation.Shell.Shell;
using Hal.Core.Presentation.Infrastructure;
using Hal.Core.Presentation.Infrastructure.Converters;
using Hal.Core.Infrastructure.Services.Dialogs;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.RulesEngine.Interfaces;
using MaxSurvey.Core.UnitsManager.Service;
using Sperry.TempMgr.App.Interfaces;
//using Sperry.TempMgr.App.Interfaces.Services;
//using Sperry.TempMgr.App.Configuration;
//using Sperry.TempMgr.App.Services;
// using RestSharp;

using IMessageService = Hal.Core.Infrastructure.Services.Dialogs.IMessageService;
using SaveCommand = Hal.Core.Presentation.Navigation.Commands.SaveCommand;
using Hal.Core.DomainModel.Infrastructure.Metadata;
//using Sperry.TempMgr.App.Infrastructure;
using Hal.Core.Infrastructure.Mef;

namespace Sperry.TempMgr.App.Bootstrapper
{
    public class TempBootstrapper //: MefBootstrapper
    {
        /*private const string PluginsFolder = "Plugins";
        private Window _splashWindow;
        private IRegionManager _regionManager;

        [Import]
        public Lazy<IMessageService> MessageService { get; set; }

        public TempBootstrapper(Window splash)
        {
            _splashWindow = splash;
            SetupCulture();

            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            Dispatcher.CurrentDispatcher.UnhandledException += OnDispatcherUnhandledException;
        }

        protected override void ConfigureAggregateCatalog()
        {
            _splashWindow = new Dialogs.SplashWindow("Preparing...");
            Application.Current.Dispatcher.Invoke(() => _splashWindow.Show(), DispatcherPriority.Background);

            base.ConfigureAggregateCatalog();

            AggregateCatalog.Catalogs.Add(new AssemblyCatalog(GetType().Assembly));
            AggregateCatalog.Catalogs.Add(new AssemblyCatalog("Hal.Core.Presentation.Shell.dll"));
            AggregateCatalog.Catalogs.Add(new AssemblyCatalog("Hal.Core.Infrastructure.dll"));
            AggregateCatalog.Catalogs.Add(new AssemblyCatalog("Hal.Core.Presentation.Infrastructure.dll"));
            AggregateCatalog.Catalogs.Add(new AssemblyCatalog("Hal.Core.DomainModel.Infrastructure.dll"));

            AggregateCatalog.Catalogs.Add(new AssemblyCatalog(typeof(SaveCommand).Assembly));
            AggregateCatalog.Catalogs.Add(new AssemblyCatalog(typeof(IRulesEngine).Assembly));
            AggregateCatalog.Catalogs.Add(new AssemblyCatalog(typeof(IConfigurationProvider).Assembly));
            AggregateCatalog.Catalogs.Add(new AssemblyCatalog(typeof(UnitSystem).Assembly));

                        
            var registration = new RegistrationBuilder();
            registration.ForType<RestSharp.RestClient>()
                        .SelectConstructor(c => new RestSharp.RestClient())
                        .Export<IRestClient>();
            var restSharpCatalog = new AssemblyCatalog(typeof(RestSharp.RestClient).Assembly, registration);
            AggregateCatalog.Catalogs.Add(restSharpCatalog);
            

            string pluginPath = Path.Combine(Path.GetDirectoryName(GetType().Assembly.Location), PluginsFolder);
            if (Directory.Exists(pluginPath))
            {
                AggregateCatalog.Catalogs.Add(new DirectoryCatalog(pluginPath));
            }
        }

        protected override void ConfigureContainer()
        {
            base.ConfigureContainer();

            Container.ComposeExportedValue<IRegionManager>(_regionManager);
            Container.ComposeExportedValue<IMefContainerProvider>(new MefContainerProvider(Container, AggregateCatalog));
            //ServiceLocator.SetLocatorProvider(() => new MefServiceLocatorProvider(Container));
        }

        protected override RegionAdapterMappings ConfigureRegionAdapterMappings()
        {
            _regionManager = Container.GetExportedValue<IRegionManager>();
            return base.ConfigureRegionAdapterMappings();
        }

        protected override DependencyObject CreateShell()
        {
            var shellService = Container.GetExportedValue<IShellService>();
            var shellWindow = shellService?.ShellWindow;

            if (shellWindow != null)
            {
                Application.Current.MainWindow = shellWindow;

                shellWindow.Closed += (s, e) => Application.Current.Shutdown();
                shellWindow.ContentRendered += (s, e) =>
                {
                    _splashWindow?.Close();
                    _splashWindow = null;
                };

                shellWindow.Show();
            }

            return shellWindow;
        }

        protected override void InitializeShell()
        {
            base.InitializeShell();
        }

        protected override void InitializeModules()
        {
            base.InitializeModules();
            ApplyStaticConverters();
        }

        private void ApplyStaticConverters()
        {
            var metadataProvider = new Lazy<IBaseMetadataProvider>(() => Container.GetExportedValue<IBaseMetadataProvider>());

            DataValueConverter.Instance.MetadataProvider = metadataProvider;
            DataValueSelfConverter.Instance.MetadataProvider = metadataProvider;
            DataValueRangeConverter.Instance.MetadataProvider = metadataProvider;
            EAttributeToPresentationUnitLabelConverter.Instance.MetadataProvider = metadataProvider;
            RequiredFieldToBoolConverter.Instance.MetadataProvider = metadataProvider;
            ReverseRequiredFieldToBoolConverter.Instance.MetadataProvider = metadataProvider;
        }

        private void SetupCulture()
        {
            var culture = new CultureInfo(MaxSurveyConstants.DefaultCultureCode)
            {
                DateTimeFormat = {
                    ShortDatePattern = MaxSurveyConstants.DefaultDatePattern,
                    LongTimePattern = MaxSurveyConstants.DefaultTimePattern
                }
            };

            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                ShowError("Unhandled Exception", ex.Message);
            }
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            ShowError("UI Thread Exception", e.Exception.Message);
            e.Handled = true;
        }

        private void ShowError(string title, string message)
        {
            try
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch
            {
                // Avoid crash during error reporting
            }
        } */
    }
}
