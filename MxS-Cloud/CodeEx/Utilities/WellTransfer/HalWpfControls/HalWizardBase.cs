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
    public class HalWizardBase : UserControl
    {
        public HalWizardBase()
        {
            UserUpdated += new UserUpdatedHandler(HalWizardPageBase_ValidationUpdated);
        }

        private bool _enableCancel = false;
        public bool EnableCancel
        {
            get { return _enableCancel; }
            set
            {
                _enableCancel = value;
            }
        }

        private bool _isFinish = false;
        public bool IsFinish
        {
            get { return _isFinish; }
            set
            {
                _isFinish = value;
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
                    OnCheckValidation(_isValid);
                }
            }
        }

        private HalWizardBase _next;
        public HalWizardBase Next
        {
            get { return (_next); }
            set { _next = value; }
        }

        private HalWizardBase _previous;
        public HalWizardBase Previous
        {
            get { return (_previous); }
            set { _previous = value; }
        }

        private void HalWizardPageBase_ValidationUpdated()
        {
            CheckValidation();
        }

        virtual public bool CheckValidation()
        {
            return true;
        }

        public delegate void ValidationHandler(bool isValid);
        public event ValidationHandler ValidationUpdated;
        public void OnCheckValidation(bool isValid)
        {
            if (ValidationUpdated != null)
                ValidationUpdated(isValid);
        }
        public delegate void UserUpdatedHandler();
        public event UserUpdatedHandler UserUpdated;
        public void OnUserUpdate()
        {
            if (UserUpdated != null)
                UserUpdated();
        }
    }   
}
