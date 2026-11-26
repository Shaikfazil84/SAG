using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;

namespace Sperry.TempMgr.App.Utilities
{
    public static class TempAppRunningHelper
    {
        // Constants for window display state
        private const int SW_RESTORE = 9;

        // This must match your Main Window title exactly
        private const string MainWindowTitle = "Template Application Manager";

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        public static bool AlreadyRunning()
        {
            Process currentProcess = Process.GetCurrentProcess();
            Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);

            if (processesByName.Length > 1)
            {
                foreach (var process in processesByName)
                {
                    Console.WriteLine("AlreadyRunning()::process name::"+ process.ProcessName);
                    if (process.Id != currentProcess.Id)
                    {
                        IntPtr hWnd = FindWindow(null, MainWindowTitle);
                        if (hWnd != IntPtr.Zero)
                        {
                            // Restore if minimized
                            ShowWindow(hWnd, SW_RESTORE);
                            SetForegroundWindow(hWnd);
                        }
                        else
                        {
                            MessageBox.Show("Another instance is running, but its window could not be found.",
                                            "Already Running", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
