/*using MaxSurvey.Core.Common.Enums;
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


namespace Sperry.TempMgr.App.Views
{
    public partial class CustomMessageBox : Window
    {
        public CustomMessageBox()
        {
            InitializeComponent();
            
        }
        public CustomMessageBox(string message)
        {
            InitializeComponent();
            MessageText.Text = message;
        }

        public CustomMessageBox(string message, MessageType type)
        {
            InitializeComponent();
            MessageText.Text = message;
            ApplyStyle(type);
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            Close();
        }

        public static void Show(string message)
        {
            var box = new CustomMessageBox(message);
            box.ShowDialog();
        }

        public static void Show(string message, MessageType type)
        {
            var box = new CustomMessageBox(message, type);
            box.ShowDialog();
        }

        public static void ShowConfirm(string message)
        {
            CustomMessageBox.Show(message, MessageType.Confirm);
        }

        public static bool Confirm(string message, string title = "Confirmation")
        {
            var box = new CustomConfirmBox(message, title, MessageType.Confirm, MessageBoxButton.YesNo);
            return box.ShowDialog() == true && box.Result == MessageBoxResult.Yes;
        }

        public static MessageBoxResult ConfirmWithCancel(string message, string title = "Confirmation")
        {
            var box = new CustomConfirmBox(message, title, MessageType.Confirm, MessageBoxButton.YesNoCancel);
            box.ShowDialog();
            return box.Result;
        }

        private void ApplyStyle(MessageType type)
        {
            switch (type)
            {
                case MessageType.Information:
                    MessageBorder.BorderBrush = Brushes.LightBlue;
                    MessageBorder.Background = Brushes.DarkSlateBlue;
                    break;

                case MessageType.Warning:
                    MessageBorder.BorderBrush = Brushes.Gold;
                    MessageBorder.Background = Brushes.DarkGoldenrod;
                    break;

                case MessageType.Error:
                    MessageBorder.BorderBrush = Brushes.IndianRed;
                    MessageBorder.Background = Brushes.DarkRed;
                    break;

                case MessageType.Confirm:
                    MessageBorder.BorderBrush = Brushes.LightGreen;
                    MessageBorder.Background = Brushes.DarkGreen;
                    break;
            }
        }
    }
}*/


using MaxSurvey.Core.Common.Enums;
using System;
using System.Windows;
using System.Windows.Media;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Sperry.TempMgr.App.Views
{
    public partial class CustomMessageBox : Window
    {
        public MessageBoxResult Result { get; private set; } = MessageBoxResult.None;

        public CustomMessageBox()
        {
            InitializeComponent();
        }

        public CustomMessageBox(string message)
        {
            InitializeComponent();
            MessageText.Text = message;
            OkButton.Visibility = Visibility.Visible;
        }

        public CustomMessageBox(string message, MessageType type)
        {
            InitializeComponent();
            MessageText.Text = message;
            ApplyStyle(type);

            if (type == MessageType.Confirm)
            {
                // By default, Confirm shows Yes/No
                ShowConfirmButtons(false);
            }
            else
            {
                OkButton.Visibility = Visibility.Visible;
            }
        }

        private void ShowConfirmButtons(bool includeCancel)
        {
            OkButton.Visibility = Visibility.Collapsed;
            YesButton.Visibility = Visibility.Visible;
            NoButton.Visibility = Visibility.Visible;
            CancelButton.Visibility = includeCancel ? Visibility.Visible : Visibility.Collapsed;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.OK;
            DialogResult = true;
            Close();
        }

        private void YesButton_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.Yes;
            DialogResult = true;
            Close();
        }

        private void NoButton_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.No;
            DialogResult = false;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Result = MessageBoxResult.Cancel;
            DialogResult = false;
            Close();
        }

        public static void Show(string message)
        {
            var box = new CustomMessageBox(message);
            box.ShowDialog();
        }

        public static void Show(string message, MessageType type)
        {
            var box = new CustomMessageBox(message, type);
            box.ShowDialog();
        }

        public static bool Confirm(string message, string title = "Template Manager")
        {
            var box = new CustomMessageBox(message, MessageType.Confirm);
            box.Title = title;
            box.ShowConfirmButtons(false);
            return box.ShowDialog() == true && box.Result == MessageBoxResult.Yes;
        }

        public static MessageBoxResult ConfirmWithCancel(string message, string title = "Template Manager")
        {
            var box = new CustomMessageBox(message, MessageType.Confirm);
            box.Title = title;
            box.ShowConfirmButtons(true);
            box.ShowDialog();
            return box.Result;
        }

        private void ApplyStyle(MessageType type)
        {
            MessageBorder.Background = Brushes.SlateGray;
            //Console.WriteLine("CustomMessageBox::ApplyStyle()::SlateGray BG applied.");
           /* switch (type)
            {
                case MessageType.Information:
                    //MessageBorder.BorderBrush = Brushes.LightBlue;
                    MessageBorder.Background = Brushes.SlateGray;
                    break;

                case MessageType.Warning:
                    //MessageBorder.BorderBrush = Brushes.Gold;
                    MessageBorder.Background = Brushes.SlateGray;
                    break;

                case MessageType.Error:
                    //MessageBorder.BorderBrush = Brushes.IndianRed;
                    MessageBorder.Background = Brushes.SlateGray;
                    break;

                case MessageType.Confirm:
                    //MessageBorder.BorderBrush = Brushes.LightGreen;
                    MessageBorder.Background = Brushes.SlateGray;
                    break;
            }*/
        }
    }
}

