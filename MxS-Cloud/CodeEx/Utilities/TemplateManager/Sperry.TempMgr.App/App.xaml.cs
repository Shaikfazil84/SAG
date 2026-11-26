using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Registration;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using MaxSurvey.Core.Infrastructure.Configuration;
using Hal.Core.Presentation.Shell.Shell;
using Microsoft.Practices.Prism.Events;
using Sperry.TempMgr.App.Controller;
using Sperry.TempMgr.App.Interfaces;
using System.ComponentModel;
using System.Reflection;
using Sperry.TempMgr.App.Bootstrapper;
using Microsoft.Practices.Prism.Regions;
using Hal.Core.Presentation.Shell;
using Hal.Core.Infrastructure.Services;
using Hal.Core.Infrastructure.Services.Dialogs;
using Hal.Core.Presentation.Infrastructure.Services;
using Hal.Core.Presentation.Shell.Chrome;
using Hal.Core.Presentation.Shell.AvalonDockSupport;
using Hal.Core.Presentation.Infrastructure.Dialogs;
using Microsoft.Practices.ServiceLocation;
using System.ComponentModel.Composition.Registration;
using RestSharp;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Model;
using Sperry.TempMgr.App.Views;
using Sperry.TempMgr.App.ViewModels;
using Microsoft.Practices.Prism.MefExtensions;
using MaxSurvey.Client.Common.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using Sperry.TempMgr.App.Interfaces.Services;
using Sperry.TempMgr.App;
using MaxSurvey.Client.Common.Models.PMR.DPA;
using Newtonsoft.Json;
using MaxSurvey.Client.Common.Interfaces;
using Sperry.TempMgr.App.ViewModel;
using MaxSurvey.Client.Infrastructure.Utilities;
using Sperry.TempMgr.App.Utilities;
using System.Diagnostics;
using Sperry.TempMgr.App.Dialogs;
using Sperry.TempMgr.App.License;

namespace Sperry.TempMgr.App
{
    /// Interaction logic for App.xaml   
    public partial class App : Application
    {
        private CompositionContainer _container;
        private Mutex _instanceMutex;
        private bool _inAppDispatcherUnhandledException;

        public static Dictionary<string, ColumnOptions> GlobalDefaultColumnOptions { get; private set; } = new Dictionary<string, ColumnOptions>();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            if (TempAppRunningHelper.AlreadyRunning())
            {
                Shutdown();
                return;
            }

            // Check license before proceeding
            if (!CheckLicense())
            {
                Shutdown();
                return;
            }

            RunTokenGenerator();
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string relativePath = @"Resources\CorrectedSurveyColumnOptions.json";
            string fullPath = Path.Combine(baseDir, relativePath);

            try
            {
              
                if (!File.Exists(fullPath))
                {
                    Console.WriteLine($"[ERROR] ColumnOptions JSON not found at: {fullPath}");
                    return;
                }
                string json = File.ReadAllText(fullPath);
                var columns = JsonConvert.DeserializeObject<List<ColumnItem>>(json);
                if (columns != null && columns.Count > 0)
                {
                    GlobalDefaultColumnOptions["CorrectedSurveyGrid"] = new ColumnOptions(columns);
                    //Console.WriteLine($"[INFO] Loaded {columns.Count} column items into GlobalDefaultColumnOptions.");
                }
                else
                {
                    Console.WriteLine("[WARNING] JSON was read but no columns were deserialized.");
                }
            }
            catch (CompositionException ex)
            {
                MessageBox.Show("Creation details::" + ex.ToString()); // Or log to file
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EXCEPTION] Failed to load column options JSON: {ex.Message}");
            }
            // 2) Global exception handler
            DispatcherUnhandledException += OnDispatcherUnhandledException;
            var catalog = new AggregateCatalog();

            // Load the current assembly and all DLLs in main directory, from 3rdParty folder if exists.
            // catalog.Catalogs.Add(new AssemblyCatalog(typeof(LogonAPI).Assembly));
            catalog.Catalogs.Add(new AssemblyCatalog(typeof(App).Assembly));
            catalog.Catalogs.Add(new DirectoryCatalog(baseDir, "*.dll"));

            // Add RestSharp dynamically
            var registration = new RegistrationBuilder();
            registration.ForType<RestClient>()
                        .SelectConstructor(builder => new RestClient())
                        .Export<IRestClient>();
            var restCatalog = new AssemblyCatalog(typeof(RestClient).Assembly, registration);
            catalog.Catalogs.Add(restCatalog);

            var thirdParty = Path.Combine(baseDir, "3rdParty");
            if (Directory.Exists(thirdParty))
            {
                catalog.Catalogs.Add(new DirectoryCatalog(thirdParty, "*.dll"));
            }

            var libs = Path.Combine(baseDir, "Libs");
            if (Directory.Exists(libs))
            {
                catalog.Catalogs.Add(new DirectoryCatalog(libs, "*.dll"));
            }
            _container = new CompositionContainer(catalog);
            MefComposition.Container = _container;

            try
            {

                //var eventAggregator = new EventAggregator();
                //_container.ComposeExportedValue<IEventAggregator>(eventAggregator);

                var regionManager = new RegionManager();
                _container.ComposeExportedValue<IRegionManager>(regionManager);
                _container.ComposeParts(this);

                var exports = _container.Catalog.Parts.SelectMany(p => p.ExportDefinitions);
                foreach (var export in exports)
                {
                    //Debugging purposes.
                    //System.Diagnostics.Debug.WriteLine($"Exported dependency: {export.ContractName}");
                }
                ServiceLocator.SetLocatorProvider(() => new MefServiceLocatorAdapter(_container));

                Lazy<LogonAPI> logon = _container.GetExport<LogonAPI>();
                if (logon != null)
                {
                    Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                    LogonAPI objlogon = logon.Value;
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        //_splashWindow.Close();
                        //_splashWindow = null;
                    },
                        DispatcherPriority.Background);
                    var dialog = objlogon.ShowDialog();
                    if (!dialog.HasValue || dialog.Value == false)
                    {
                        // Shutdown the application properly instead of Environment.Exit
                        Shutdown();
                        return;
                    }

                    objlogon.Close();
                    objlogon.DataContext = null;
                    objlogon = null;
                    _container.ReleaseExport(logon);
                    logon = null;
                }




                var listController = _container.GetExportedValue<IExpImpTemplateManager>();
                //Console.WriteLine("OnStartup()::List Controller details: " + listController.ToString());

                var appController = _container.GetExportedValue<ITempAppMgr>();
                //Console.WriteLine("OnStartup()::AppTemp Controller details: " + appController.ToString());
                var tpAppController = (TempAppController)appController;
                appController.Show();
                
                // Only set ShutdownMode if the application is not shutting down
                if (Current != null && Current.ShutdownMode != ShutdownMode.OnExplicitShutdown)
                {
                    Application.Current.ShutdownMode = ShutdownMode.OnMainWindowClose;
                }
                //_container.ComposeExportedValue<IExpImpTemplateManager>(listController);
                //var appViewModel = _container.GetExportedValue<TempAppViewModel>();
                //Console.WriteLine("OnStartup()::TempApp Details: " + appViewModel.ToString());
                //var appController = new TempAppController(listController,appViewModel);
                //var expImpController = (ExportImportTemplateListController)controller;
                //var viewModel = expImpController.GetViewModel();
                //Console.WriteLine("Controller type casted: " + controller.GetType().FullName);
                //controller.Show(templateType);
                //controller.Show();
            }
            catch (ReflectionTypeLoadException rtle)
            {
                var loaderExceptions = rtle.LoaderExceptions;

                foreach (var ex in loaderExceptions)
                {
                    MessageBox.Show(ex.Message, "Loader Exception", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                File.WriteAllLines("LoaderErrors.txt", loaderExceptions.Select(le => le.ToString()));
            }


            catch (ImportCardinalityMismatchException icm)
            {
                var path = Path.Combine(baseDir, "ImportCardErrors.txt");
                File.WriteAllText(path, icm.ToString());
                MessageBox.Show($"Import cardinality mismatch - see {path}", "MEF Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
            catch (CompositionException cex)
            {
                var path = Path.Combine(baseDir, "CompositionErrors.txt");
                File.WriteAllText(path, cex.ToString());
                MessageBox.Show($"MEF composition failed - see {path}", "MEF Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
            catch (Exception ex)
            {
                var path = Path.Combine(baseDir, "StartupFatalError.txt");
                File.WriteAllText(path, ex.ToString());
                MessageBox.Show($"Unexpected error - see {path}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
        protected override void OnExit(ExitEventArgs e)
        {
            _instanceMutex?.ReleaseMutex();
            _instanceMutex?.Dispose();
            System.Diagnostics.Debug.WriteLine("Application is shutting down gracefully.");
            base.OnExit(e);
            // Forcefully kill the process if still running
            //System.Diagnostics.Process.GetCurrentProcess().Kill();
        }

        private bool CheckLicense()
        {

            try
            {
                var licenseChecker = new LicenseChecker();
                var licenseHelper = new LicenseHelper(licenseChecker);
                
                string message = string.Empty;
                string role = licenseHelper.CheckLicense(out message);

                if (string.IsNullOrEmpty(role))
                {
                    string errorMessage = string.IsNullOrEmpty(message) 
                        ? "No valid license found for Template Manager. Please contact your system administrator." 
                        : $"License check failed: {message}";
                    
                    MessageBox.Show(errorMessage, "License Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                // Successfully validated license
                Console.WriteLine($"License validated for role: {role}");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking license: {ex.Message}", "License Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            if (_inAppDispatcherUnhandledException) return;
            _inAppDispatcherUnhandledException = true;
            MessageBox.Show($"Unhandled exception:\n{e.Exception}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
            _inAppDispatcherUnhandledException = false;
        }

        static Process _tokenGeneratorProcess = new Process();
        private void RunTokenGenerator()
        {
            try
            {
                string path = @"MxSTokenGenerator\MxSTokenGenerator.exe";
                _tokenGeneratorProcess = new Process();
                _tokenGeneratorProcess.StartInfo.FileName = path;
                _tokenGeneratorProcess.StartInfo.CreateNoWindow = true;
                _tokenGeneratorProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                _tokenGeneratorProcess.StartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(path);
                _tokenGeneratorProcess.StartInfo.UseShellExecute = false;
                _tokenGeneratorProcess.Start();
            }
            catch (Exception ex)
            {

            }
        }
    }
}
