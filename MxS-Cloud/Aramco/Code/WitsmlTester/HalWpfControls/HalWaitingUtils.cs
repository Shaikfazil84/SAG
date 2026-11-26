using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Halliburton.Visualization.Dialogs;

namespace Halliburton.Visualization
{
    public class HalWaitingUtils
    {
        private static HalWaiting _callBackWaitingUI = null;

        public static void UpdateDisplayMessage(string message)
        {
            if (_callBackWaitingUI != null)
            {
                lock (_callBackWaitingUI)
                {
                    _callBackWaitingUI.Dispatcher.Invoke(new ThreadStart(delegate()
                    {
                        _callBackWaitingUI.Message = message;
                    }));
                }
            }
        }
        //public static void ShowWaitingDialog(string message, System.Windows.Forms.Form owner, ThreadStart backgroundThread)
        //{
        //    double left = owner == null ? double.NaN : owner.Left + owner.Width / 2;
        //    double top = owner == null ? double.NaN : owner.Top + owner.Height / 2;
        //    if (owner != null)
        //    {
        //        owner.Activate();
        //        owner.Enabled = false;
        //    }

        //    Thread foregroundThread = ShowWaitingDialog(left, top, message, backgroundThread);

        //    if (owner != null)
        //        owner.Enabled = true;

        //    if (_callBackWaitingUI != null)
        //        _callBackWaitingUI.Dispatcher.Invoke(new ThreadStart(_callBackWaitingUI.Close));

        //    foregroundThread.Abort();
        //}

        private static Thread m_ForegroundThread = null;
        public static void ShowWaitingDialog(string message, Window owner)
        {
            double left = owner == null ? double.NaN : owner.Left + owner.Width / 2;
            double top = owner == null ? double.NaN : owner.Top + owner.Height / 2;
            if (owner != null)
            {
                owner.Activate();
                owner.IsEnabled = false;
            }

            m_ForegroundThread = ShowWaitingDialog(left, top, message, null);
        }
        public static void ShowWaitingDialog(string message, Window owner, ThreadStart backgroundThread)
        {
            double left = owner == null ? double.NaN : owner.Left + owner.ActualWidth / 2;
            double top = owner == null ? double.NaN : owner.Top + owner.ActualHeight / 2;
            if (owner != null)
            {
                owner.Activate();
                owner.IsEnabled = false;
            }

            Thread foregroundThread = ShowWaitingDialog(left, top, message, backgroundThread);

            if (owner != null)
                owner.IsEnabled = true;

            if (_callBackWaitingUI != null)
                _callBackWaitingUI.Dispatcher.Invoke(new ThreadStart(_callBackWaitingUI.Close));

            foregroundThread.Abort();
        }
        private static Thread ShowWaitingDialog(double left, double top, string message, ThreadStart backgroundThread)
        {
            HalWaiting doThisDirtyTrickToRefreshGuiInWpf = new HalWaiting(true);
            lock (doThisDirtyTrickToRefreshGuiInWpf)
            {
                _callBackWaitingUI = null;
                doThisDirtyTrickToRefreshGuiInWpf.Visibility = Visibility.Collapsed;
                doThisDirtyTrickToRefreshGuiInWpf.Show();
                doThisDirtyTrickToRefreshGuiInWpf.Close();

                Thread foregroundThread = new Thread
                (
                    delegate()
                    {
                        HalWaiting waitingUI = new HalWaiting(message);
                        if (left != double.NaN && top != double.NaN)
                        {
                            waitingUI.Left = left - waitingUI.Width / 2;
                            waitingUI.Top = top - waitingUI.Height / 2;
                        }
                        _callBackWaitingUI = waitingUI;
                        waitingUI.ShowDialog();
                    }
                );
                foregroundThread.TrySetApartmentState(ApartmentState.STA);
                foregroundThread.Start();

                int maxTimeout = 0;
                while (_callBackWaitingUI == null)
                {
                    Thread.Sleep(5);
                    maxTimeout += 5;
                    if (maxTimeout > 500)
                        break;
                }
                if (backgroundThread != null)
                {
                    backgroundThread.Invoke();
                }

                return foregroundThread;
            }
        }
        public static void CloseWaitingUI()
        {
            if (_callBackWaitingUI != null)
            {
                _callBackWaitingUI.Dispatcher.Invoke(new ThreadStart(_callBackWaitingUI.Close));
                _callBackWaitingUI = null;
            }
            else
                m_ForegroundThread.Abort();
        }
    }
}
