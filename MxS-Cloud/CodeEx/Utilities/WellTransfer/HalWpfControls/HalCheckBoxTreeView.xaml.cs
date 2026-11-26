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
using System.ComponentModel;
using System.Windows.Controls.Primitives;

namespace Halliburton.Visualization
{
    /// <summary>
    /// Interaction logic for HalCheckBoxTreeView.xaml
    /// </summary>
    public partial class HalCheckBoxTreeView : TreeView
    {
        public HalCheckBoxTreeView()
        {
            InitializeComponent();    
        }
    }

    #region TreeItems
    /// <summary>
    /// The following link was referenced as a guide to creating the Treeview checkbox logic
    /// http://www.codeproject.com/KB/WPF/TreeViewWithCheckBoxes.aspx
    /// </summary>
    public class HalTreeViewModel : INotifyPropertyChanged
    {
        #region MemberVariables
        private HalTreeViewModel _parent;
        private bool? _isChecked = false;
        private bool? _isExpanded = true;
        private FontWeight _FontWeight = FontWeights.Normal;
        private bool _isSelected = false;
        private string _Name = "";
        private string _extraLabel = "";
        private Visibility _checkBoxVisibility = Visibility.Visible;
        private Visibility _nodeVisibility = Visibility.Visible;
        #endregion MemberVariables
          
        #region event
        public event HalTreeViewModelIsCheckEventHandler PreviewHalTreeViewModelIsCheckEvent;
        #endregion event

        #region Properties
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                if (value != _Name)
                {
                    _Name = value;
                    NotifyPropertyChanged("Name");
                }
            }
        }
        public string ExtraLabel
        {
            get
            {
                return _extraLabel;
            }
            set
            {
                if (value != _extraLabel)
                {
                    _extraLabel = value;
                    NotifyPropertyChanged("ExtraLabel");
                }
            }
        }
        public List<HalTreeViewModel> Children { get; set; }
        public int Tier { get; private set; }
        
        public HalTreeViewModel Parent 
        {
            get
            {
                return _parent;
            }                 
        }

        public bool? IsChecked
        {
            get 
            { 
                return _isChecked; 
            }
            set 
            {
                // Dispatch event so related clients can take action and possibly prevent the tunneling of the event
                // Return of true means the event has been handled, and do not continue with current process
                if (PreviewDispatchHalTreeViewModelIsCheckEvent() == false)
                {
                    SetIsChecked(value, true, true);
                }
                
            }
        }

        public Visibility NodeVisibility
        {
            get
            {
                return _nodeVisibility;
            }
            set
            {
                _nodeVisibility = value;
                NotifyPropertyChanged("NodeVisibility");
            }
        }

        public Visibility CheckBoxVisibility
        {
            get
            {
                return _checkBoxVisibility;
            }
            set
            {
                _checkBoxVisibility = value;
                NotifyPropertyChanged("CheckBoxVisibility");
            }
        }

        public bool? IsExpanded
        {
            get
            {
                return _isExpanded; ; 
            }            
            set
            {
                if (value != _isExpanded)
                {
                    _isExpanded = value;
                    NotifyPropertyChanged("IsExpanded");
                }

                // Expand all the way up to the root.
                if (_isExpanded == true)
                {
                    if (_parent != null)
                    {
                        _parent.IsExpanded = true;
                    }
                }
                else
                {
                    foreach (HalTreeViewModel child in this.Children )
                    {
                        child.IsExpanded = false;
                    }
                }

            }

        }
        public bool IsSelected
        {
            get
            {
                return _isSelected;
            }
            set
            {
                if (value != _isSelected)
                {
                    _isSelected = value;
                    NotifyPropertyChanged("IsSelected");
                }
            }
        }

        public FontWeight FontWeightProp
        {
            get
            {
                return _FontWeight;
            }
            set
            {
                _FontWeight = value;
                NotifyPropertyChanged("FontWeightProp");
            }
        }
                       
        #endregion Properties

        #region Constructor
        public HalTreeViewModel(string name) : this (name, null) 
        {
            
        }
        public HalTreeViewModel(string name, HalTreeViewModel parent)
        {
            Name = name;
            _parent = parent;
            Children = new List<HalTreeViewModel>();

            if (_parent == null)
            {
                Tier = 0;
            }
            else 
            {
                Tier = _parent.Tier + 1;
            }
        }
        #endregion Constructor

        #region Methods
        #region IsChecked
         /// <summary>
         /// Use this method if you need to restrict checking/unchecking parent and children
        /// </summary>
        public void SetIsChecked(bool? value, bool updateChildren, bool updateParent)
        {
            if (value == _isChecked) return;

            _isChecked = value;

            if (updateChildren && _isChecked.HasValue) Children.ForEach(c => c.SetIsChecked(_isChecked, true, false));

            if (updateParent && _parent != null)
            {
                _parent.SetIsChecked(_isChecked, false, true);                
            }

            NotifyPropertyChanged("IsChecked");
        }
               
        #endregion
        
        /// <summary>
        /// This method raises the event which causes all the event handlers in the event
        /// invocation list to be executed in the order they were added.
        /// Return of true means the event has been handled, and do not continue with current process
        /// </summary>
        private bool PreviewDispatchHalTreeViewModelIsCheckEvent()
        {            
            if (PreviewHalTreeViewModelIsCheckEvent != null)
            {
               HalTreeViewModelIsCheckEventArgs args = new HalTreeViewModelIsCheckEventArgs(this);
               PreviewHalTreeViewModelIsCheckEvent(args);
               return args.Handled;
            }
            return false;
        }               
                        
        // This method adds an event handler (delegate) to the event invocation list.
        // Any class that has a method that returns void and takes a single
        // HalTreeViewModelIsCheckEventArgs argument can subscribe to this event.
        public void SubscribeToPreviewHalTreeViewModelIsCheckEvent(HalTreeViewModelIsCheckEventHandler eventHandler)
        {
            if (eventHandler != null)
            {
                PreviewHalTreeViewModelIsCheckEvent += eventHandler;
            }
        }

        // This method removes an event handler (delegate) from the event invocation 
        // list.
        // Any class that has subscribed to the event can unsubscribe
        public void UnsubscribeToPreviewHalTreeViewModelIsCheckEvent(HalTreeViewModelIsCheckEventHandler eventHandler)
        {
            if (eventHandler != null)
            {
                PreviewHalTreeViewModelIsCheckEvent -= eventHandler;
            }
        }

        public void InitializeParentRelationship()
        {
            foreach (HalTreeViewModel child in Children)
            {
                child._parent = this;
                child.InitializeParentRelationship();
            }
        }

        #endregion Methods

        #region INotifyPropertyChanged Members

        void NotifyPropertyChanged(string info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
                        
        }

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion
    }

    public class VirtualToggleButton 
    {

        #region attached properties

        #region IsChecked

        /// <summary>
        /// IsChecked Attached Dependency Property
        /// </summary>
        public static readonly DependencyProperty IsCheckedProperty =
            DependencyProperty.RegisterAttached("IsChecked", typeof(Nullable<bool>), typeof(VirtualToggleButton),
                new FrameworkPropertyMetadata((Nullable<bool>)false,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
                    new PropertyChangedCallback(OnIsCheckedChanged)));

        /// <summary>
        /// Gets the IsChecked property.  This dependency property 
        /// indicates whether the toggle button is checked.
        /// </summary>
        public static Nullable<bool> GetIsChecked(DependencyObject d)
        {
            return (Nullable<bool>)d.GetValue(IsCheckedProperty);
        }

        /// <summary>
        /// Sets the IsChecked property.  This dependency property 
        /// indicates whether the toggle button is checked.
        /// </summary>
        public static void SetIsChecked(DependencyObject d, Nullable<bool> value)
        {
            d.SetValue(IsCheckedProperty, value);
        }

        /// <summary>
        /// Handles changes to the IsChecked property.
        /// </summary>
        private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UIElement pseudobutton = d as UIElement;
            if (pseudobutton != null)
            {
                Nullable<bool> newValue = (Nullable<bool>)e.NewValue;
                if (newValue == true)
                {
                    RaiseCheckedEvent(pseudobutton);
                }
                else if (newValue == false)
                {
                    RaiseUncheckedEvent(pseudobutton);
                }
                else
                {
                    RaiseIndeterminateEvent(pseudobutton);
                }
            }
        }

        #endregion

        #region CheckBoxVisibility

        /// <summary>
        /// CheckBoxVisibility Attached Dependency Property
        /// </summary>
        public static readonly DependencyProperty CheckBoxVisibilityProperty =
            DependencyProperty.RegisterAttached("CheckBoxVisibility", typeof(Visibility), typeof(VirtualToggleButton),
                new FrameworkPropertyMetadata(Visibility.Visible));
                

        /// <summary>
        /// Gets the CheckBoxVisibility property.  
        /// </summary>
        public static Visibility GetCheckBoxVisibility(DependencyObject d)
        {
            return (Visibility)d.GetValue(CheckBoxVisibilityProperty);
        }

        /// <summary>
        /// Sets the CheckBoxVisibility property.  
        /// </summary>
        public static void SetCheckBoxVisibility(DependencyObject d, Visibility value)
        {
            d.SetValue(CheckBoxVisibilityProperty, value);
        }

        #endregion
        
        #region IsThreeState

        /// <summary>
        /// IsThreeState Attached Dependency Property
        /// </summary>
        public static readonly DependencyProperty IsThreeStateProperty =
            DependencyProperty.RegisterAttached("IsThreeState", typeof(bool), typeof(VirtualToggleButton),
                new FrameworkPropertyMetadata((bool)false));

        /// <summary>
        /// Gets the IsThreeState property.  This dependency property 
        /// indicates whether the control supports two or three states.  
        /// IsChecked can be set to null as a third state when IsThreeState is true.
        /// </summary>
        public static bool GetIsThreeState(DependencyObject d)
        {
            return (bool)d.GetValue(IsThreeStateProperty);
        }

        /// <summary>
        /// Sets the IsThreeState property.  This dependency property 
        /// indicates whether the control supports two or three states. 
        /// IsChecked can be set to null as a third state when IsThreeState is true.
        /// </summary>
        public static void SetIsThreeState(DependencyObject d, bool value)
        {
            d.SetValue(IsThreeStateProperty, value);
        }

        #endregion

        #region IsVirtualToggleButton

        /// <summary>
        /// IsVirtualToggleButton Attached Dependency Property
        /// </summary>
        public static readonly DependencyProperty IsVirtualToggleButtonProperty =
            DependencyProperty.RegisterAttached("IsVirtualToggleButton", typeof(bool), typeof(VirtualToggleButton),
                new FrameworkPropertyMetadata((bool)false,
                    new PropertyChangedCallback(OnIsVirtualToggleButtonChanged)));

        /// <summary>
        /// Gets the IsVirtualToggleButton property.  This dependency property 
        /// indicates whether the object to which the property is attached is treated as a VirtualToggleButton.  
        /// If true, the object will respond to keyboard and mouse input the same way a ToggleButton would.
        /// </summary>
        public static bool GetIsVirtualToggleButton(DependencyObject d)
        {
            return (bool)d.GetValue(IsVirtualToggleButtonProperty);
        }

        /// <summary>
        /// Sets the IsVirtualToggleButton property.  This dependency property 
        /// indicates whether the object to which the property is attached is treated as a VirtualToggleButton.  
        /// If true, the object will respond to keyboard and mouse input the same way a ToggleButton would.
        /// </summary>
        public static void SetIsVirtualToggleButton(DependencyObject d, bool value)
        {
            d.SetValue(IsVirtualToggleButtonProperty, value);
        }

        /// <summary>
        /// Handles changes to the IsVirtualToggleButton property.
        /// </summary>
        private static void OnIsVirtualToggleButtonChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            IInputElement element = d as IInputElement;
            if (element != null)
            {
                if ((bool)e.NewValue)
                {
                    element.MouseLeftButtonDown += OnMouseLeftButtonDown;
                    element.KeyDown += OnKeyDown;
                }
                else
                {
                    element.MouseLeftButtonDown -= OnMouseLeftButtonDown;
                    element.KeyDown -= OnKeyDown;
                }
            }
        }

        
        #endregion

        #region routed events

        #region Checked

        /// <summary>
        /// A static helper method to raise the Checked event on a target element.
        /// </summary>
        /// <param name="target">UIElement or ContentElement on which to raise the event</param>
        internal static RoutedEventArgs RaiseCheckedEvent(UIElement target)
        {
            if (target == null)
            {
                return null;
            }

            RoutedEventArgs args = new RoutedEventArgs();
            args.RoutedEvent = ToggleButton.CheckedEvent;
            RaiseEvent(target, args);
            return args;
        }

        #endregion

        #region Unchecked

        /// <summary>
        /// A static helper method to raise the Unchecked event on a target element.
        /// </summary>
        /// <param name="target">UIElement or ContentElement on which to raise the event</param>
        internal static RoutedEventArgs RaiseUncheckedEvent(UIElement target)
        {
            if (target == null)
            {
                return null;
            }
            RoutedEventArgs args = new RoutedEventArgs();
            args.RoutedEvent = ToggleButton.UncheckedEvent;
            RaiseEvent(target, args);
            return args;
        }

        #endregion

        #region Indeterminate

        /// <summary>
        /// A static helper method to raise the Indeterminate event on a target element.
        /// </summary>
        /// <param name="target">UIElement or ContentElement on which to raise the event</param>
        internal static RoutedEventArgs RaiseIndeterminateEvent(UIElement target)
        {
            if (target == null)
            {
                return null;
            }
            RoutedEventArgs args = new RoutedEventArgs();
            args.RoutedEvent = ToggleButton.IndeterminateEvent;
            RaiseEvent(target, args);
            return args;
        }

        #endregion
       
        #endregion

        #region private methods

        private static void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            UpdateIsChecked(sender as DependencyObject);
        }

        private static void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.OriginalSource == sender)
            {
                if (e.Key == Key.Space)
                {
                    // ignore alt+space which invokes the system menu
                    if ((Keyboard.Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt)
                    {
                        return;
                    }
                    UpdateIsChecked(sender as DependencyObject);
                    e.Handled = true;

                }
                else if (e.Key == Key.Enter && (bool)(sender as DependencyObject).GetValue(KeyboardNavigation.AcceptsReturnProperty))
                {
                    UpdateIsChecked(sender as DependencyObject);
                    e.Handled = true;
                }
            }
        }

        private static void UpdateIsChecked(DependencyObject d)
        {
            Nullable<bool> isChecked = GetIsChecked(d);
            if (isChecked == true)
            {
                SetIsChecked(d, GetIsThreeState(d) ? (Nullable<bool>)null : (Nullable<bool>)false);
            }
            else
            {
                SetIsChecked(d, isChecked.HasValue);
            }
        }

        private static void RaiseEvent(DependencyObject target, RoutedEventArgs args)
        {
            if (target is UIElement)
            {
                (target as UIElement).RaiseEvent(args);
            }
            else if (target is ContentElement)
            {
                (target as ContentElement).RaiseEvent(args);
            }
        }

        #endregion
        #endregion attached properties
    }
    #endregion TreeItems

#region HalTreeViewModel custom events
    //class for our event arguments that is derived from EventArgs
    public class HalTreeViewModelIsCheckEventArgs: EventArgs
    {
        #region Member Variables
        private HalTreeViewModel _source;
        private bool _handled;
        #endregion Member Variables

        #region Properties
        public bool Handled
        {
            get
            {
                return _handled;
            }
            set
            {
                _handled = value;
            }
        }
        public HalTreeViewModel Source
        {
            get
            {
                return _source;
            }
        }
        
        #endregion Properites

        #region Constructor
        public HalTreeViewModelIsCheckEventArgs(HalTreeViewModel Source)
        {
            _source = Source;          
        }
        #endregion Constructor

    }

    // Create a delegate for the event notification messages. It has a return 
    // type of void and takes an instance of our AccountBalanceEventArgs class as 
    // the only argument. It does not have to be declared inside a class.
    public delegate void HalTreeViewModelIsCheckEventHandler(HalTreeViewModelIsCheckEventArgs e);


#endregion HalTreeViewModel custom events
}
