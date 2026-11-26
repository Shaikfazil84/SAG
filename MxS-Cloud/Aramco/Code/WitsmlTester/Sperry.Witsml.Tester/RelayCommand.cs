using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Sperry.Witsml.Tester
{
    public class RelayCommand : ICommand
    {
        #region Fields
        readonly Action<object> _execute;
        readonly Action<object> _postExecute;
        readonly Predicate<object> _canExecute;
        #endregion Fields

        #region Init
        public RelayCommand(Action<object> execute)
            : this(execute, null, null)
        {
        }

        public RelayCommand(Action<object> execute, Action<object> postExecute, Predicate<object> canExecute)
        {
            if (execute == null)
                throw new ArgumentNullException("execute");

            _execute = execute;
            _canExecute = canExecute;
            _postExecute = postExecute;
        }
        #endregion Init

        #region ICommand Members
        [DebuggerStepThrough]
        public bool CanExecute(object parameter)
        {
            return _canExecute == null ? true : _canExecute(parameter);
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
            if (_postExecute != null)
            {
                _postExecute(parameter);
            }
        }
        #endregion ICommand Members
    }
}