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
using System.Windows.Shapes;
using Halliburton.Visualization.Dialogs;

namespace Halliburton.Visualization.Dialogs
{
    /// <summary>
    /// Interaction logic for HalWizardPage.xaml
    /// </summary>
    public partial class HalWizard : UserControl
    {  
        public HalWizard()
        {            
            InitializeComponent();       
        }    

        private HalWizardPageBase _currentPage;
        private Window _owner;

        public delegate void PageTitleChangeHandler(string title);
        public event PageTitleChangeHandler PageTitleUpdated;
        private string _pageTitle;
        public string PageTitle
        {
            get { return _pageTitle; }
            set 
            {
                if (_pageTitle != value)
                {
                    _pageTitle = value;
                    if (PageTitleUpdated != null)
                        PageTitleUpdated(_pageTitle);
                    OnLoadPage(_pageTitle);
                }
            }
        }
    
        //public static readonly DependencyProperty FinishButtonVisibilityProperty
        //    = DependencyProperty.Register("FinishButtonVisibility", typeof(Visibility), typeof(HalWizard), new FrameworkPropertyMetadata(Visibility.Collapsed));

        //public Visibility FinishButtonVisibility
        //{
        //    get { return (Visibility)GetValue(FinishButtonVisibilityProperty); }
        //    set { SetValue(FinishButtonVisibilityProperty, value); }
        //}

        //public static readonly DependencyProperty NextButtonVisibilityProperty
        //     = DependencyProperty.Register("NextButtonVisibility", typeof(Visibility), typeof(HalWizard), new FrameworkPropertyMetadata(Visibility.Visible));

        //public Visibility NextButtonVisibility
        //{
        //    get { return (Visibility)GetValue(NextButtonVisibilityProperty); }
        //    set { SetValue(NextButtonVisibilityProperty, value); }
        //}

        public static readonly DependencyProperty PrevButtonVisibilityProperty
           = DependencyProperty.Register("PrevButtonVisibility", typeof(Visibility), typeof(HalWizard), new FrameworkPropertyMetadata(Visibility.Visible));

        public Visibility PrevButtonVisibility
        {
            get { return (Visibility)GetValue(PrevButtonVisibilityProperty); }
            set { SetValue(PrevButtonVisibilityProperty, value); }
        }

        public static readonly DependencyProperty IsEnableFinishProperty
              = DependencyProperty.Register("EnableFinish", typeof(bool), typeof(HalWizard), new FrameworkPropertyMetadata(false));

        public bool EnableFinish
        {
            get { return (bool)GetValue(IsEnableFinishProperty); }
            set { SetValue(IsEnableFinishProperty, value); }
        }

        public static readonly DependencyProperty IsEnableCancelProperty
                = DependencyProperty.Register("EnableCancel", typeof(bool), typeof(HalWizard), new FrameworkPropertyMetadata(true));

        public bool EnableCancel
        {
            get { return (bool)GetValue(IsEnableCancelProperty); }
            set { SetValue(IsEnableCancelProperty, value); }
        }

        public static readonly DependencyProperty IsEnableNextProperty
               = DependencyProperty.Register("EnableNext", typeof(bool), typeof(HalWizard), new FrameworkPropertyMetadata(false));

        public bool EnableNext
        {
            get { return (bool)GetValue(IsEnableNextProperty); }
            set { SetValue(IsEnableNextProperty, value); }
        }

        private void SetEnableFinishButton(bool isFinish)
        {
            EnableFinish = isFinish;
            //if (isFinish == true)
            //{
            //    NextButtonVisibility = Visibility.Collapsed;
            //    FinishButtonVisibility = Visibility.Visible;
            //}
            //else
            //{
            //    NextButtonVisibility = Visibility.Visible;
            //    FinishButtonVisibility = Visibility.Collapsed;
            //}
        }

        void SetEnableNext(bool enableNext)
        {
            EnableNext = enableNext;
        }

        private void SetEnableCancel(bool enableCancel)
        {
            EnableCancel = enableCancel;
        }

        //private void SetButtonOnValidation(bool isValid)
        //{
        //    if (isValid == true)
        //        EnableNext = true;
        //    else
        //        EnableNext = false;
        //}
    
        public void Load(HalWizardPageBase page, Window owner)
        {
            _owner = owner;
            HalWaitingUtils.ShowWaitingDialog("Loading...", owner, delegate()
            {
                PageTitle = page.PageTitle;
                _currentPage = page;
                //_currentPage.IsValid = _currentPage.ValidateForNextPage();
                //page.ValidationUpdated += new HalWizardPageBase.ValidationHandler(SetButtonOnValidation);  
                page.FinishUpdated += new HalWizardPageBase.FinishUpdatedHandler(SetEnableFinishButton);
                page.EnableCancelUpdated += new HalWizardPageBase.EnableCanCelUpdatedHandler(SetEnableCancel);
                page.EnableNextUpdated += new HalWizardPageBase.EnableNextUpdatedHandler(SetEnableNext);
                EnableNext = page.EnableNext;
                EnableCancel = page.EnableCancel;
                SetEnableFinishButton(page.IsFinish);
                PrevButtonVisibility = Visibility.Collapsed;
                grid.Children.Add(page);
                //for (int i = 0; i < 1000000000; i++) { }
            });
        }

        public void GetHalNextPage(Action<HalWizardPageBase> halNextButtonClicked)
        {
            HalWaitingUtils.ShowWaitingDialog("Validating current Page", _owner, delegate()
            {
                _currentPage.IsValid = _currentPage.ValidateForNextPage();
            });
            if (_currentPage.IsValid)
            {
                HalWaitingUtils.ShowWaitingDialog("Loading Next Page", _owner, delegate()
                {

                    halNextButtonClicked(_currentPage);
                    grid.Children.Clear();
                    if (_currentPage.Next != null)
                    {
                        //_currentPage.IsValid = _currentPage.ValidateForNextPage();
                        _currentPage.Next.Previous = _currentPage;
                        _currentPage = _currentPage.Next;
                        PageTitle = _currentPage.PageTitle;
                        //_currentPage.ValidationUpdated += new HalWizardPageBase.ValidationHandler(SetButtonOnValidation);
                        _currentPage.FinishUpdated += new HalWizardPageBase.FinishUpdatedHandler(SetEnableFinishButton);
                        _currentPage.EnableCancelUpdated += new HalWizardPageBase.EnableCanCelUpdatedHandler(SetEnableCancel);
                        _currentPage.EnableNextUpdated += new HalWizardPageBase.EnableNextUpdatedHandler(SetEnableNext);
                        EnableNext = _currentPage.EnableNext;
                        EnableCancel = _currentPage.EnableCancel;
                        grid.Children.Add(_currentPage);
                        SetEnableFinishButton(_currentPage.IsFinish);
                    }
                    else
                        EnableNext = false;
                    if (_currentPage != null)
                        PrevButtonVisibility = Visibility.Visible;
                    //for (int i = 0; i < 1000000000; i++) { }
                });
            }
        }

        private void HalPreviousButton_Click(object sender, EventArgs e)
        {
            HalWaitingUtils.ShowWaitingDialog("Loading Previous Page", _owner, delegate()
           {
               grid.Children.Clear();
               if (_currentPage.Previous != null)
               {
                   _currentPage = _currentPage.Previous;
                   PageTitle = _currentPage.PageTitle;
                   
                   //_currentPage.IsValid = _currentPage.ValidateForNextPage();
                   //_currentPage.ValidationUpdated += new HalWizardPageBase.ValidationHandler(SetButtonOnValidation);
                   _currentPage.FinishUpdated += new HalWizardPageBase.FinishUpdatedHandler(SetEnableFinishButton);
                   _currentPage.EnableCancelUpdated += new HalWizardPageBase.EnableCanCelUpdatedHandler(SetEnableCancel);
                   _currentPage.EnableNextUpdated += new HalWizardPageBase.EnableNextUpdatedHandler(SetEnableNext);
                   EnableNext = _currentPage.EnableNext;
                   EnableCancel = _currentPage.EnableCancel;
                   grid.Children.Add(_currentPage);
                   SetEnableFinishButton(_currentPage.IsFinish);
               }

               if (_currentPage.Previous == null)
                   PrevButtonVisibility = Visibility.Collapsed;
           });
        }

        private void HalFinishButton_Click(object sender, EventArgs e)
        {
            HalWaitingUtils.ShowWaitingDialog("Finishing Wizard", _owner, delegate()
            {
                _currentPage.IsValid = _currentPage.ValidateForNextPage();
                if (_currentPage.IsValid)
                {
                    OnFinishButtonClick(_currentPage);
                }
            });
        }

        private void halCancel_Click(object sender, EventArgs e)
        {
            OnCancelButtonClick(_currentPage);
        }

        private void halNext_Click(object sender, EventArgs e)
        {
            OnNextButtonClick(_currentPage);
        }

        public delegate void LoadPageHanlder(string currentPageTitle);
        public event LoadPageHanlder LoadPageUpdated;
        public void OnLoadPage(string currentPageTitle)
        {
            if (LoadPageUpdated != null)
                LoadPageUpdated(currentPageTitle);
        }

        public delegate void NextButtonClickHandler(HalWizardPageBase currentPage);
        public event NextButtonClickHandler NextButtonClickUpdated;
        public void OnNextButtonClick(HalWizardPageBase currentPage)
        {
            if (NextButtonClickUpdated != null)
                NextButtonClickUpdated(currentPage);
        }

        public delegate void FinishButtonClickHandler(HalWizardPageBase currentPage);
        public event FinishButtonClickHandler FinishButtonClickUpdated;
        public void OnFinishButtonClick(HalWizardPageBase currentPage)
        {
            if (FinishButtonClickUpdated != null)
                FinishButtonClickUpdated(currentPage);
        }

        public delegate void CancelButtonClickHandler(HalWizardPageBase currentPage);
        public event CancelButtonClickHandler CancelButtonClickUpdated;
        public void OnCancelButtonClick(HalWizardPageBase currentPage)
        {
            if (CancelButtonClickUpdated != null)
                CancelButtonClickUpdated(currentPage);
        }
    }
}
