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

namespace Halliburton.Visualization
{
    public class HalWizardPageBase : UserControl
    {
        public HalWizardPageBase()
        {
            //UserUpdated += new UserUpdatedHandler(HalWizardPageBase_ValidationUpdated);
        }

        private string _pageTitle = "";
        public string PageTitle
        {
            get { return _pageTitle; }
            set { _pageTitle = value; }
        }

        private bool _enableNext = false;
        public bool EnableNext
        {
            get { return _enableNext; }
            set
            {
                if (_enableNext != value)
                {
                    _enableNext = value;
                    OnEnableNextUpdate(_enableNext);
                }
            }
        }
        
        private bool _enableCancel = false;
        public bool EnableCancel
        {
            get { return _enableCancel; }
            set
            {
                if (_enableCancel != value)
                {
                    _enableCancel = value;
                    OnEnableCancelUpdate(_enableCancel);
                }
            }
        }

        private bool _isFinish = false;
        public bool IsFinish
        {
            get { return _isFinish; }
            set
            {
                if (_isFinish != value)
                {
                    _isFinish = value;
                    OnFinishUpdate(_isFinish);
                }
            }
        }

        private bool _isValid = false;
        public bool IsValid
        {
            get { return _isValid; }
            set
            {
                if (_isValid != value)
                {
                    _isValid = value;
                    //OnCheckValidation(_isValid);
                }
            }
        }

        private HalWizardPageBase _next;
        public HalWizardPageBase Next
        {
            get { return (_next); }
            set { _next = value; }
        }

        private HalWizardPageBase _previous;
        public HalWizardPageBase Previous
        {
            get { return (_previous); }
            set { _previous = value; }
        }

        private void HalWizardPageBase_ValidationUpdated()//check validation when user input changed
        {
            IsValid = ValidateForNextPage();
        }

        virtual public bool ValidateForNextPage()
        {
            return true;
        }

        //public delegate void ValidationHandler(bool isValid);
        //public event ValidationHandler ValidationUpdated;
        //public void OnCheckValidation(bool isValid)
        //{
        //    if (ValidationUpdated != null)
        //        ValidationUpdated(isValid);
        //}

        public delegate void UserUpdatedHandler();
        public event UserUpdatedHandler UserUpdated;
        public void OnUserUpdate()
        {
            if (UserUpdated != null)
                UserUpdated();
        }

        public delegate void FinishUpdatedHandler(bool isFinish);
        public event FinishUpdatedHandler FinishUpdated;
        public void OnFinishUpdate(bool isFinish)
        {
            if (FinishUpdated != null)
                FinishUpdated(isFinish);
        }

        public delegate void EnableCanCelUpdatedHandler(bool enableCancel);
        public event EnableCanCelUpdatedHandler EnableCancelUpdated;
        public void OnEnableCancelUpdate(bool enableCancel)
        {
            if (EnableCancelUpdated != null)
                EnableCancelUpdated(enableCancel);
        }

        public delegate void EnableNextUpdatedHandler(bool enableNext);
        public event EnableNextUpdatedHandler EnableNextUpdated;
        public void OnEnableNextUpdate(bool enableNext)
        {
            if (EnableNextUpdated != null)
                EnableNextUpdated(enableNext);
        }
    }   
}
