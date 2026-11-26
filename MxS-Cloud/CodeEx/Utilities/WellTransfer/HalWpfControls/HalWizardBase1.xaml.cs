using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Halliburton.Visualization
{
    /// <summary>
    /// Interaction logic for HalWizardBase1.xaml
    /// </summary>
    public partial class HalWizardBase1 : UserControl
    {
        public HalWizardBase1()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty FinishButtonVisibilityProperty
            = DependencyProperty.Register("FinishButtonVisibility", typeof(Visibility), typeof(HalWizardBase1), new FrameworkPropertyMetadata(Visibility.Collapsed));

        public Visibility FinishButtonVisibility
        {
            get { return (Visibility)GetValue(FinishButtonVisibilityProperty); }
            set { SetValue(FinishButtonVisibilityProperty, value); }
        }

        public static readonly DependencyProperty NextButtonVisibilityProperty
             = DependencyProperty.Register("NextButtonVisibility", typeof(Visibility), typeof(HalWizardBase1), new FrameworkPropertyMetadata(Visibility.Visible));

        public Visibility NextButtonVisibility
        {
            get { return (Visibility)GetValue(NextButtonVisibilityProperty); }
            set { SetValue(NextButtonVisibilityProperty, value); }
        }

        public static readonly DependencyProperty PrevButtonVisibilityProperty
           = DependencyProperty.Register("PrevButtonVisibility", typeof(Visibility), typeof(HalWizardBase1), new FrameworkPropertyMetadata(Visibility.Visible));

        public Visibility PrevButtonVisibility
        {
            get { return (Visibility)GetValue(PrevButtonVisibilityProperty); }
            set { SetValue(PrevButtonVisibilityProperty, value); }
        }

        public static readonly DependencyProperty IsEnableCancelProperty
                = DependencyProperty.Register("EnableCancel", typeof(bool), typeof(HalWizardBase1), new FrameworkPropertyMetadata(false));

        public bool EnableCancel
        {
            get { return (bool)GetValue(IsEnableCancelProperty); }
            set { SetValue(IsEnableCancelProperty, value); }
        }

        public static readonly DependencyProperty IsEnableNextProperty
               = DependencyProperty.Register("EnableNext", typeof(bool), typeof(HalWizardBase1), new FrameworkPropertyMetadata(false));

        public bool EnableNext
        {
            get { return (bool)GetValue(IsEnableNextProperty); }
            set { SetValue(IsEnableNextProperty, value); }
        }

        public void Load(HalWizardBase page)
        {
            _content.Content = page;
            //grid.Children.Add(page);
          
            //EnableCancel = page.EnableCancel;
            //SetButtonsVisibility(page.IsFinish);
            //_currentPage = page;
            //PrevButtonVisibility = Visibility.Collapsed;
            //page.ValidationUpdated += new HalWizardBase.ValidationHandler(SetButtonOnValidation);
        }

            private void HalPreviousButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
            {
        //        grid.Children.Clear();
        //        if (_currentPage.Previous != null)
        //        {
        //            _currentPage = _currentPage.Previous;
        //            _currentPage.ValidationUpdated += new HalWizardBase.ValidationHandler(SetButtonOnValidation);
        //            EnableNext = _currentPage.CheckValidation();
        //            grid.Children.Add(_currentPage);
        //            SetButtonsVisibility(_currentPage.IsFinish);
        //            EnableCancel = _currentPage.EnableCancel;
        //        }

        //        if (_currentPage.Previous == null)
        //            PrevButtonVisibility = Visibility.Collapsed;

            }

        private void HalFinishButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            
        }

        private void halCancel_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            
        }


    }
}
