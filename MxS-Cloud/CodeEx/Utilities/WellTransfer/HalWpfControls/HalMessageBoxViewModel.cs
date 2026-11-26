using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Halliburton.Visualization.Dialogs;

namespace Halliburton.Visualization
{
    public class HalMessageBoxViewModel:INotifyPropertyChanged
    {
        private HalMessageBox _view;

        private string _title;
        public string Title
        {
            get { return _title; }
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged("Title");
                }
            }
        }

        private Visibility _helpButtonTitle;
        public Visibility HelpButtonTitle
        {
            get { return _helpButtonTitle; }
            set
            {
                if (_helpButtonTitle != value)
                {
                    _helpButtonTitle = value;
                    OnPropertyChanged("HelpButtonTitle");
                }
            }
        }

        private ImageSource _titleIcon;
        public ImageSource TitleIcon
        {
            get { return _titleIcon; }
            set
            {
                _titleIcon = value;
                OnPropertyChanged("TitleIcon");
            }
        }

        private string _message;
        public string Message
        {
            get { return _message; }
            set
            {
                if (_message != value)
                {
                    _message = value;
                    OnPropertyChanged("Message");
                }
            }
        }

        private ImageSource _messageImageSource;
        public ImageSource MessageImageSource
        {
            get { return _messageImageSource; }
            set
            {
                _messageImageSource = value;
                OnPropertyChanged("MessageImageSource");
            }
        }

        private Visibility _yesNoVisibility;
        public Visibility YesNoVisibility
        {
            get { return _yesNoVisibility; }
            set
            {
                if (_yesNoVisibility != value)
                {
                    _yesNoVisibility = value;
                    OnPropertyChanged("YesNoVisibility");
                }
            }
        }

        private Visibility _oKVisibility;
        public Visibility OkVisibility
        {
            get { return _oKVisibility; }
            set
            {
                if (_oKVisibility != value)
                {
                    _oKVisibility = value;
                    OnPropertyChanged("OkVisibility");
                }
            }
        }

        private Visibility _cancelVisibility;
        public Visibility CancelVisibility
        {
            get { return _cancelVisibility; }
            set
            {
                if (_cancelVisibility != value)
                {
                    _cancelVisibility = value;
                    OnPropertyChanged("CancelVisibility");
                }
            }
        }

        private Visibility _closelVisibility;
        public Visibility CloseVisibility
        {
            get { return _closelVisibility; }
            set
            {
                if (_closelVisibility != value)
                {
                    _closelVisibility = value;
                    OnPropertyChanged("CloseVisibility");
                }
            }
        }

        private double _height;
        public double MessageBoxHeight
        {
            get { return _height; }
            set
            {
                if (_height != value)
                {
                    _height = value;
                    OnPropertyChanged("MessageBoxHeight");
                }
            }
        }

        public HalMessageBoxViewModel(HalMessageBox view, string title, string message, HalMessageBoxButtons buttonOption, HalMessageBoxImage image, double messageBoxHeight, Visibility helpButtonVisibility, ImageSource titleIcon)
        {         
            _view = view;
            Message = message;
            HelpButtonTitle = helpButtonVisibility;
            TitleIcon = titleIcon;
            Title = title;
            SetButtonVisibility(buttonOption);
            SetImageSource(image);
            MessageBoxHeight = messageBoxHeight;         
        }

        private void SetImageSource(HalMessageBoxImage image)
        {
            string source = "/Sperry.RTS.DataWriter.HalWpfControls;component/Images/Default.png";
            switch (image)
            {
                case HalMessageBoxImage.Alert:
                    source = "/Sperry.RTS.DataWriter.HalWpfControls;component/Images/Alert.png";
                    break;
                case HalMessageBoxImage.Error:
                    source = "/Sperry.RTS.DataWriter.HalWpfControls;component/Images/Error.png";
                    break;
                case HalMessageBoxImage.OK:
                    source = "/Sperry.RTS.DataWriter.HalWpfControls;component/Images/checkmark.png";
                    break;
                case HalMessageBoxImage.Question:
                    source = "/Sperry.RTS.DataWriter.HalWpfControls;component/Images/Question.png";
                    break;
                default:
                    source = "/Sperry.RTS.DataWriter.HalWpfControls;component/Images/Default.png";
                    break;

            }
            Uri imageUri = SperryUtils.ConstructUri(source, UriKind.RelativeOrAbsolute);
            MessageImageSource = new BitmapImage(imageUri);
        }

        private void SetButtonVisibility(HalMessageBoxButtons buttonOption)
        {
            switch (buttonOption)
            {
                case HalMessageBoxButtons.YesNo:
                    OkVisibility = CancelVisibility = CloseVisibility = Visibility.Collapsed;
                    break;
                case HalMessageBoxButtons.YesNoCancel:
                    OkVisibility = CloseVisibility = Visibility.Collapsed;
                    break;
                case HalMessageBoxButtons.OK:
                    YesNoVisibility = CancelVisibility = CloseVisibility = Visibility.Collapsed;
                    break;
                case HalMessageBoxButtons.OKClose:
                    YesNoVisibility = CancelVisibility = Visibility.Collapsed;
                    break;
                case HalMessageBoxButtons.OKCancel:
                    CloseVisibility = YesNoVisibility = Visibility.Collapsed;
                    break;
                default:
                    OkVisibility = CancelVisibility = YesNoVisibility = Visibility.Collapsed;
                    break;
            }       
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
