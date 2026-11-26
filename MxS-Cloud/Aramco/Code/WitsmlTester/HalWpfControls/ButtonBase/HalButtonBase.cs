using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Threading;
using System.Windows.Media;
using System.Windows.Threading;
using System.Collections.Generic;

namespace Halliburton.Visualization
{
    public class HalButtonBase : UserControl, ICommandSource
    {
        static HalButtonBase()
        {
            CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(HalButtonBase), new PropertyMetadata((ICommand)null, new PropertyChangedCallback(CommandChanged)));
            CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(HalButtonBase), new FrameworkPropertyMetadata((object)null));
            CommandTargetProperty = DependencyProperty.Register("CommandTarget", typeof(IInputElement), typeof(HalButtonBase), new FrameworkPropertyMetadata((IInputElement)null));
        }

        public delegate void ClickHandler(object sender, EventArgs e);
        public event EventHandler Click;
        protected EventHandler canExecuteChangedHandler;

        public static readonly DependencyProperty CommandProperty;
        public static readonly DependencyProperty CommandParameterProperty;
        public static readonly DependencyProperty CommandTargetProperty;

        public static void SetIsFlashing(UIElement element, bool value)
        {
            element.SetValue(IsFlashingProperty, value);
        }
        public static bool GetIsFlashing(UIElement element)
        {
            return (bool)element.GetValue(IsFlashingProperty);
        }
        public static DependencyProperty IsFlashingProperty = DependencyProperty.RegisterAttached("IsFlashing", typeof(bool), typeof(HalButtonBase), new PropertyMetadata(false, new PropertyChangedCallback(IsFlashingChanged)));

        public static void SetIsSelected(UIElement element, bool value)
        {
            element.SetValue(IsSelectedProperty, value);
        }
        public static bool GetIsSelected(UIElement element)
        {
            return (bool)element.GetValue(IsSelectedProperty);
        }
        public static DependencyProperty IsSelectedProperty = DependencyProperty.RegisterAttached("IsSelected", typeof(bool), typeof(HalButtonBase), new PropertyMetadata(false, new PropertyChangedCallback(IsSelectedChanged)));


        public virtual ICommand Command
        {
            get { return (ICommand)GetValue(CommandProperty); }
            set { SetValue(CommandProperty, value); }
        }

        public virtual object CommandParameter
        {
            get { return (object)GetValue(CommandParameterProperty); }
            set { SetValue(CommandParameterProperty, value); }
        }

        public virtual IInputElement CommandTarget
        {
            get { return (IInputElement)GetValue(CommandTargetProperty); }
            set { SetValue(CommandTargetProperty, value); }
        }

        // Command dependency property change callback.
        protected static void CommandChanged(DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            HalButtonBase button = (HalButtonBase)d;
            button.HookUpCommand((ICommand)e.OldValue, (ICommand)e.NewValue);
        }


        protected static void IsSelectedChanged(DependencyObject buttonObj, DependencyPropertyChangedEventArgs e)
        {
            if (buttonObj is Button)
            {
                Button button = (Button)buttonObj;
                if (GetIsSelected(button))
                {                  
                   ((Button)buttonObj).SetResourceReference(Button.BackgroundProperty, "GlowButton");    
                }
                else
                {                 
                    ((Button)buttonObj).SetResourceReference(Button.BackgroundProperty, "ButtonBackground");    
                }
            }
        }

        protected static void IsFlashingChanged(DependencyObject buttonObj, DependencyPropertyChangedEventArgs e)
        {
            if (buttonObj is Button)
            {
                lock (_flashLock)
                {
                    try
                    {
                        if (!_timers.ContainsKey(buttonObj))
                        {
                            _timers.Add(buttonObj, null);
                        }
                        if (GetIsFlashing(((Button)buttonObj)))
                        {
                            if (_timers[buttonObj] == null)
                            {
                                //TODO: The interval should be dp and the default value should be 500 
                                _timers[buttonObj] = new Timer(new TimerCallback(FlashButton), ((Button)buttonObj), 0, 500);
                            }
                        }
                        else
                        {
                            if (_timers[buttonObj] != null)
                            {
                                _timers[buttonObj].Change(int.MaxValue, int.MaxValue);
                                _timers[buttonObj].Dispose();
                                _timers[buttonObj] = null;
                            }                           
                            ((Button)buttonObj).SetResourceReference(Button.BackgroundProperty, "ButtonBackground");    
                        }
                    }
                    catch { }
                }
            }
        }

        static Dictionary<object, Timer> _timers = new Dictionary<object,Timer>();
        static object _flashLock = new object();
        public static void FlashButton(object buttonObj)
        {
            try
            {
                ((Button)buttonObj).Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Background, new Action(() =>
                {
                    if (GetIsFlashing((UIElement)buttonObj))
                    {
                        //TODO: The flashing should be changed to ColorAnimation.
                        if (((Button)buttonObj).Background.ToString() == ((Brush)((Button)buttonObj).FindResource("HighlightSkin")).ToString())
                        {
                            ((Button)buttonObj).SetResourceReference(Button.BackgroundProperty, "ButtonBackground");                           
                        }
                        else
                        {
                            ((Button)buttonObj).SetResourceReference(Button.BackgroundProperty, "HighlightSkin");                          
                        }
                    }
                    else
                        ((Button)buttonObj).SetResourceReference(Button.BackgroundProperty, "ButtonBackground");                           
                }));
            }           
            catch { }
        }

        protected virtual void Button_Click(object sender, RoutedEventArgs e)
        {
            if (this.Command != null)
            {
                RoutedCommand command = Command as RoutedCommand;

                if (command != null)
                {
                    command.Execute(CommandParameter, CommandTarget);
                }
                else
                {
                    ((ICommand)Command).Execute(CommandParameter);
                }
            }
            else if (this.Click != null)
                this.Click(this, e);
        }

        // Add a new command to the Command Property.
        private void HookUpCommand(ICommand oldCommand, ICommand newCommand)
        {
            // If oldCommand is not null, then we need to remove the handlers.
            if (oldCommand != null)
            {
                RemoveCommand(oldCommand, newCommand);
            }

            AddCommand(oldCommand, newCommand);
        }

        // Remove an old command from the Command Property.
        private void RemoveCommand(ICommand oldCommand, ICommand newCommand)
        {
            EventHandler handler = CanExecuteChanged;
            oldCommand.CanExecuteChanged -= handler;
        }

        // Add the command.
        private void AddCommand(ICommand oldCommand, ICommand newCommand)
        {
            EventHandler handler = new EventHandler(CanExecuteChanged);
            canExecuteChangedHandler = handler;
            if (newCommand != null)
            {
                newCommand.CanExecuteChanged += canExecuteChangedHandler;
            }
        }

        private void CanExecuteChanged(object sender, EventArgs e)
        {

            if (this.Command != null)
            {
                RoutedCommand command = this.Command as RoutedCommand;

                // If a RoutedCommand.
                if (command != null)
                {
                    if (command.CanExecute(CommandParameter, CommandTarget))
                    {
                        this.IsEnabled = true;
                    }
                    else
                    {
                        this.IsEnabled = false;
                    }
                }
                // If a not RoutedCommand.
                else
                {
                    if (Command.CanExecute(CommandParameter))
                    {
                        this.IsEnabled = true;
                    }
                    else
                    {
                        this.IsEnabled = false;
                    }
                }
            }
        }
    }
}
