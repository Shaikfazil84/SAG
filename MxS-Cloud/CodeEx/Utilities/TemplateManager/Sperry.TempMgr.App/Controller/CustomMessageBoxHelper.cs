/* using MaxSurvey.Core.Common.Enums;
using Sperry.TempMgr.App.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Sperry.TempMgr.App.Controller
{
    public static class CustomMessageBoxHelper
    {
        public static void ShowWarning(string message)
        {
            CustomMessageBox.Show(message, MessageType.Warning);
        }

        public static void ShowError(string message)
        {
            CustomMessageBox.Show(message, MessageType.Error);
        }

        public static void ShowInfo(string message)
        {
            CustomMessageBox.Show(message, MessageType.Information);
        }

        public static void ShowConfirm(string message)
        {
            CustomMessageBox.Show(message, MessageType.Confirm);
        }

        /// <summary>
        /// Displays a confirmation dialog with Yes/No buttons.
        /// Returns true if Yes was clicked, false otherwise.
        /// </summary>
        public static bool Confirm(string message, string title = "Confirmation")
        {
            var box = new CustomConfirmBox(message, title, MessageType.Confirm, MessageBoxButton.YesNo);
            return box.ShowDialog() == true && box.Result == MessageBoxResult.Yes;
        }

        /// <summary>
        /// Displays a confirmation dialog with Yes/No/Cancel buttons.
        /// Returns the MessageBoxResult.
        /// </summary>
        public static MessageBoxResult ConfirmWithCancel(string message, string title = "Confirmation")
        {
            var box = new CustomConfirmBox(message, title, MessageType.Confirm, MessageBoxButton.YesNoCancel);
            box.ShowDialog();
            return box.Result;
        }
    }

    /// <summary>
    /// Internal helper window that extends CustomMessageBox to support Yes/No/Cancel.
    /// </summary>
    internal class CustomConfirmBox : CustomMessageBox
    {
        public MessageBoxResult Result { get; private set; } = MessageBoxResult.None;

        public CustomConfirmBox(string message, string title, MessageType type, MessageBoxButton buttons)
            : base(message, type)
        {
            Title = title;

            // Assuming your XAML has these named buttons:
            if (buttons == MessageBoxButton.YesNo)
            {
                YesButton.Visibility = Visibility.Visible;
                NoButton.Visibility = Visibility.Visible;
                CancelButton.Visibility = Visibility.Collapsed;
            }
            else if (buttons == MessageBoxButton.YesNoCancel)
            {
                YesButton.Visibility = Visibility.Visible;
                NoButton.Visibility = Visibility.Visible;
                CancelButton.Visibility = Visibility.Visible;
            }

            YesButton.Click += (s, e) => { Result = MessageBoxResult.Yes; DialogResult = true; Close(); };
            NoButton.Click += (s, e) => { Result = MessageBoxResult.No; DialogResult = false; Close(); };
            CancelButton.Click += (s, e) => { Result = MessageBoxResult.Cancel; DialogResult = false; Close(); };
        }
    }
} */

using MaxSurvey.Core.Common.Enums;
using Sperry.TempMgr.App.Views;
using System.Windows;

namespace Sperry.TempMgr.App.Controller
{
    public static class CustomMessageBoxHelper
    {
        public static void ShowWarning(string message)
        {
            CustomMessageBox.Show(message, MessageType.Warning);
        }

        public static void ShowError(string message)
        {
            CustomMessageBox.Show(message, MessageType.Error);
        }

        public static void ShowInfo(string message)
        {
            CustomMessageBox.Show(message, MessageType.Information);
        }

        public static void ShowConfirm(string message)
        {
            CustomMessageBox.Show(message, MessageType.Confirm);
        }

        public static bool Confirm(string message, string title = "Template Manager")
        {
            return CustomMessageBox.Confirm(message, title);
        }

        public static MessageBoxResult ConfirmWithCancel(string message, string title = "Template Manager")
        {
            return CustomMessageBox.ConfirmWithCancel(message, title);
        }
    }
}

