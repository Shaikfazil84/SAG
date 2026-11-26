using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Hal.Core.Presentation.Infrastructure.Loading;
using Hal.Core.Presentation.Infrastructure.Services;
using Hal.Core.Presentation.Shell.Shell;
using Sperry.TempMgr.App.Events;
using Microsoft.Practices.Prism.Events;
using MaxSurvey.Client.Common.Interfaces;
using MaxSurvey.Client.Infrastructure.Constants;
using MaxSurvey.Client.Infrastructure.Events;


namespace Sperry.TempMgr.App.Services
{
    [Export("TempBusyIndicatorService", typeof(IBusyIndicatorService))]
    //[Export(typeof(IBusyIndicatorService))]
    public class BusyIndicatorService : IBusyIndicatorService
    {
        private readonly IShellService _shellService;
        private readonly List<Window> _openedLoadingCollection = new List<Window>();
        private bool _isShown;
        private IEventAggregator _eventAggregator;

        [ImportingConstructor]
        public BusyIndicatorService(IShellService shellService, IEventAggregator eventAggregator)
        {
            _shellService = shellService;
            _eventAggregator = eventAggregator;
         }
        public bool IsShown
        {
            get { return _isShown; }
        }

        public void Show(string message, bool isEscKeyEnabled = false)
        {
            Show(message, _shellService.ShellWindow, isEscKeyEnabled);
        }

        public void Show(string message, Window window, bool isEscKeyEnabled = false)
        {
            var parentWindow = window;
            if (!window.IsVisible)
                parentWindow = _shellService.ShellWindow;

            ShowLoading(message, parentWindow, isEscKeyEnabled);
            SetFloatWindowsState(parentWindow, false);
            _isShown = true;
        }

        void window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                _eventAggregator.GetEvent<CancelProcessingEvent>().Publish(true);
            }
        }

        private void ShowLoading(string message, Window window, bool isEscKeyEnabled = false)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                lock (_openedLoadingCollection)
                {
                    if (_openedLoadingCollection.Contains(window))
                        UpdateLoadingMessage(message, window);
                    else
                        InitializeLoading(message, window, isEscKeyEnabled);
                }
            }, DispatcherPriority.Send);
        }
       
        private void InitializeLoading(string message, Window window, bool isEscKeyEnabled)
        {
            var showLoadingMessage = new ShowLoadingMessage(window, false, false);
            window.Tag = showLoadingMessage;

            // 1) Hook ContentRendered so we know the window has a real size.
            void OnContentRendered(object s, EventArgs e)
            {
                window.ContentRendered -= OnContentRendered;

                // 2) Now it’s safe to take the snapshot and show
                showLoadingMessage.ShowLoading();

                // 3) Wire up the progress reporter _after_ ShowLoading() has created showLoadingMessage.Loading
                var loadingReporter = new LoadingMessageProgressReporter
                {
                    LoadingMessageWindow = showLoadingMessage.Loading,
                    ProgressMessage = message
                };
                if (isEscKeyEnabled)
                    showLoadingMessage.Loading.PreviewKeyDown += window_PreviewKeyDown;

                showLoadingMessage.Loading.Topmost = false;
            }

            window.ContentRendered += OnContentRendered;

            // 4) Finally, keep track of this window so Close() can remove it later
            _openedLoadingCollection.Add(window);
        }




        private void UpdateLoadingMessage(string message, Window window)
        {
            var showLoadingMessage = window.Tag as ShowLoadingMessage;
            if (showLoadingMessage == null || showLoadingMessage.LoadingMessageProgressReport == null)
                return;

            showLoadingMessage.LoadingMessageProgressReport.ProgressMessage = message;
        }

        private void SetFloatWindowsState(UIElement shellWindow, bool enable)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                SetWindowState(shellWindow, enable);

                foreach (var window in GetAllFloatingWindows())
                {
                    SetNormalWindowState(window, enable);
                }
            });
        }

        private IEnumerable<Window> GetAllFloatingWindows()
        {
            var windows = Application.Current.Windows.OfType<Window>().Where(x =>
                (x.GetType().Name == "DockableFloatingWindow" || x.GetType().Name == "DocumentFloatingWindow")
                && x.IsVisible);
            return windows;
        }

        private void SetNormalWindowState(Window window, bool enable)
        {
            SetWindowState(window, enable);

            if (!enable)
                ShowLoading("loading", window);
        }

        private void SetWindowState(UIElement window, bool enable)
        {
            if (window != null && window.IsVisible)
                window.IsHitTestVisible = enable;
        }

        public void Close()
        {
            var parentWindow = _shellService.ShellWindow;
            CloseAllLoadings();
            SetFloatWindowsState(parentWindow, true);
        }

        private void CloseAllLoadings()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                lock (_openedLoadingCollection)
                {
                    if (_openedLoadingCollection == null)
                        return;

                    CloseAllCacheLoadings();
                    _openedLoadingCollection.Clear();
                }
            }, DispatcherPriority.Send);
        }

        private void CloseAllCacheLoadings()
        {
            foreach (var window in _openedLoadingCollection)
            {
                if (window == null)
                {
                    continue;
                }
                window.PreviewKeyDown -= window_PreviewKeyDown;
                SetWindowState(window, true);
                var showLoadingMessage = window.Tag as ShowLoadingMessage;
                if (showLoadingMessage == null)
                {
                    continue;
                }
                CloseLoadings(showLoadingMessage);
            }
        }

        private void CloseLoadings(ShowLoadingMessage showLoadingMessage)
        {
            showLoadingMessage.CloseLoading();
            if (showLoadingMessage.Loading != null)
            {
                showLoadingMessage.Loading.Close();
            }              
        }
    }
}
