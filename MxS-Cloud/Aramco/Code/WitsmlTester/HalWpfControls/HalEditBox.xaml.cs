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
using System.Runtime.Remoting;
using System.Reflection;
using System.Collections;
using System.Globalization;

namespace Halliburton.Visualization
{
    /// <summary>
    /// Interaction logic for HalEditBox.xaml
    /// </summary>
    public partial class HalEditBox : UserControl
    {
        #region Member Variables
        static string _exceptionMessage;
        private bool _isDirty = false;
        #endregion Member Variables

        public bool IsDirty
        {
            get { return _isDirty; }
            set { _isDirty = value; }
        }

        private bool _checkForDirty = false;
        public bool CheckForDirty
        {
            get { return _checkForDirty; }
            set { _checkForDirty = value; }
        }

        private string _originalText="";
        public string OriginalText
        {
            get { return _originalText; }
            set 
            {
                if (_originalText != value)
                {
                    _originalText = value;
                    OnOriginalTextUpdated();
                }

            }
        }


        private string _min="";
        public string Min
        {
            get { return _min; }
            set 
            {
                if (_min != value)
                {
                    _min = value;
                    OnRangeValueUpdated();
                }
            }
        }

        private string _max="";
        public string Max
        {
            get { return _max; }
            set
            {
                if (_max != value)
                {
                    _max = value;
                    OnRangeValueUpdated();
                }
            }
        }

        private int _caretIndex = 0;
        public int CaretIndex
        {
            get
            {
                return _caretIndex;
            }
            set
            {
                _textBox.CaretIndex = value;
            }
        }

        private string _typeName= "System.String";
        public string TypeName
        {
            get { return _typeName; }
            set { _typeName = value; }
        }

        public bool HasError
        {
            get
            {
                if (_errorImage.Visibility == System.Windows.Visibility.Visible)
                {
                    return true;
                }
                return false;
            }
        }

        public static readonly DependencyProperty SetBackToPreviousTextValueOnInvalidValueProperty
        = DependencyProperty.Register("SetBackToPreviousTextValueOnInvalidValue", typeof(bool), typeof(HalEditBox), new FrameworkPropertyMetadata(false));

        public bool SetBackToPreviousTextValueOnInvalidValue
        {
            get 
            { 
                return (bool)GetValue(SetBackToPreviousTextValueOnInvalidValueProperty); 
            }
            set 
            { 
                SetValue(SetBackToPreviousTextValueOnInvalidValueProperty, value); 
            }
        }

        public static readonly DependencyProperty CurrentTextProperty
       = DependencyProperty.Register("CurrentText", typeof(string), typeof(HalEditBox), new FrameworkPropertyMetadata(""));

        public string CurrentText
        {
            get { return _textBox.Text; }
            set { ;}
        }

        public static readonly DependencyProperty TextProperty            
        = DependencyProperty.Register("Text", typeof(string), typeof(HalEditBox), new FrameworkPropertyMetadata(""));

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public static readonly DependencyProperty TextBoxWidthProperty
        = DependencyProperty.Register("TextBoxWidth", typeof(int), typeof(HalEditBox), new FrameworkPropertyMetadata(50));

        public int TextBoxWidth
        {
            get { return (int)GetValue(TextBoxWidthProperty); }
            set { SetValue(TextBoxWidthProperty, value); }
        }

        public static readonly DependencyProperty TextBoxHeightProperty
        = DependencyProperty.Register("TextBoxHeight", typeof(int), typeof(HalEditBox), new FrameworkPropertyMetadata(20));

        public int TextBoxHeight
        {
            get { return (int)GetValue(TextBoxHeightProperty); }
            set { SetValue(TextBoxHeightProperty, value); }
        }

        public static readonly DependencyProperty TextBoxBorderBrushProperty
        = DependencyProperty.Register("TextBoxBorderBrush", typeof(Brush), typeof(HalEditBox), new FrameworkPropertyMetadata(Brushes.Gray));

        public Brush TextBoxBorderBrush
        {
            get { return (Brush)GetValue(TextBoxBorderBrushProperty); }
            set { SetValue(TextBoxBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty MaskProperty
        = DependencyProperty.Register("Mask", typeof(string), typeof(HalEditBox), new FrameworkPropertyMetadata(""));

        public string Mask
        {
            get { return (string)GetValue(MaskProperty); }
            set { SetValue(MaskProperty, value); }
        }

        public static readonly DependencyProperty MaxLengthProperty
        = DependencyProperty.Register("MaxLength", typeof(int), typeof(HalEditBox), new FrameworkPropertyMetadata(0));

        public int MaxLength
        {
            get { return (int)GetValue(MaxLengthProperty); }
            set { SetValue(MaxLengthProperty, value); }
        }

        public HalEditBox()
        {
            InitializeComponent();
            TextChanged += new TextChangedHandler(HalEditBox_TextChanged);
            // register for both handled and unhandled Executed events
            this.AddHandler(CommandManager.ExecutedEvent, new RoutedEventHandler(CommandExecuted), true);
            this.AddHandler(CommandManager.PreviewExecutedEvent, new RoutedEventHandler(CommandPreviewExecuted), true);



            // MLA: For Validation logic
            MouseDown += new MouseButtonEventHandler(HalEditBox_MouseDown);
            m_formatCheckingMap.Add(FORMATS.FLOAT, new ValidateChar(IsFloat));
            m_formatCheckingMap.Add(FORMATS.INTEGER, new ValidateChar(IsInteger));
            m_formatCheckingMap.Add(FORMATS.OUTPUT_DESCRIPTION, new ValidateChar(IsOutputDescription));
            m_formatCheckingMap.Add(FORMATS.UNSIGNED_FLOAT, new ValidateChar(IsUnsignedFloat));
            m_formatCheckingMap.Add(FORMATS.UNSIGNED_INTEGER, new ValidateChar(IsUnsignedInteger));
                       
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            //GetMethodInfoForValidTypeName();
            if(GetBindingExpression(TextProperty) == null && Text == "")
                Text = OriginalText;
            OriginalTextUpdated += new OriginalTextEventHanlder(HalEditBox_OriginalTextUpdated);
            RangeValueUpdated += new RangeValueUpdatedEventHanlder(HalEditBox_RangeValueUpdated);          
        }
        
        protected override void OnPreviewTextInput(TextCompositionEventArgs e)
        {
            OriginalText = _textBox.Text;
            if (ValidationForTextBoxExEnabled == true)                
            {                
                char[] inputCharArray = e.Text.ToCharArray();
                e.Handled = ValidateCharacterForTextbox(inputCharArray[0]);               

            }
            else
            {

                if (Mask != "")
                {
                    if (_textBox.Text.Length >= Mask.Length)
                    {
                        e.Handled = true;
                        return;
                    }
                    char[] inputChar = e.Text.ToCharArray();
                    char[] maskChar = Mask.Substring(_textBox.CaretIndex, inputChar.Length).ToCharArray();
                    for (int i = 0; i < maskChar.Length; i++)
                    {
                        switch (maskChar[i])
                        {
                            case '0': //digits 0-9
                                if (inputChar[i] < 48 || inputChar[i] > 57)
                                {
                                    e.Handled = true;
                                    return;
                                }
                                break;
                            case '9': //digits 0-9 and spaces
                                if ((inputChar[i] < 48 && inputChar[i] != 32) || inputChar[i] > 57)
                                {
                                    e.Handled = true;
                                    return;
                                }
                                break;
                            case '#': //digits 0-9, spaces, and +/-
                                if ((inputChar[i] < 48 && inputChar[i] != 32 && inputChar[i] != 43 && inputChar[i] != 45) && inputChar[i] > 57)
                                {
                                    e.Handled = true;
                                    return;
                                }
                                break;
                            case 'L': //letters A-Z and a-z
                                if ((inputChar[i] < 65 || inputChar[i] > 90) && (inputChar[i] < 97 || inputChar[i] > 122))
                                {
                                    e.Handled = true;
                                    return;
                                }
                                break;
                            case '?': //letters A-Z, a-z, and spaces
                                if (((inputChar[i] < 65 && inputChar[i] != 32) || inputChar[i] > 90) && (inputChar[i] < 97 || inputChar[i] > 122))
                                {
                                    e.Handled = true;
                                    return;
                                }
                                break;
                            case 'C': //letters A-Z, a-z, and digits 0-9
                                if (((inputChar[i] < 65 || inputChar[i] > 90) && (inputChar[i] < 97 || inputChar[i] > 122)) && (inputChar[i] < 48 || inputChar[i] > 57))
                                {
                                    e.Handled = true;
                                    return;
                                }
                                break;
                            case 'c': //letters A-Z, a-z, digits 0-9, and spaces
                                if (((inputChar[i] < 65 || inputChar[i] > 90) && (inputChar[i] < 97 || inputChar[i] > 122)) && ((inputChar[i] < 48 && inputChar[i] != 32) || inputChar[i] > 57))
                                {
                                    e.Handled = true;
                                    return;
                                }
                                break;
                            default:
                                if (inputChar[i] != maskChar[i])
                                {
                                    e.Handled = true;
                                    return;
                                }
                                break;
                        }
                    }
                }

                if (TypeName != "System.String")
                {
                    if (TypeName == "System.Double" || TypeName == "System.Single")
                    {
                        string text = ((TextBox)e.OriginalSource).Text;
                        e.Handled = !e.Text.All(cc => Char.IsNumber(cc) ||
                           ((cc == '.' || e.Text.Equals("e", StringComparison.CurrentCultureIgnoreCase)) && !text.ToUpper().Contains(cc.ToString().ToUpper()))
                         || (cc == '+' || cc == '-') && !text.Contains(cc) || (text.IndexOf("e") == text.Length - 1 || text.IndexOf("E") == text.Length - 1 || ((TextBox)e.OriginalSource).CaretIndex == 0));
                    }
                    else if (TypeName.Contains("UInt"))
                    {
                        e.Handled = !e.Text.All(cc => Char.IsNumber(cc));
                    }
                    else
                    {
                        e.Handled = !e.Text.All(cc => Char.IsNumber(cc) || cc == '-');
                    }
                }
            }
        }

        private string prevText = "";
        void HalEditBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = (System.Windows.Controls.TextBox)sender;
            if (textBox.Text == "")
            {
                _errorImage.Visibility = Visibility.Collapsed;
            }

            if (ValidationForTextBoxExEnabled == false)
            {

                if (Mask != "")
                {
                    int index = -1, offset = 1; ;
                    if (textBox.Text.Length > Mask.Length)
                    {
                        int[] diff = FindDifference(prevText, textBox.Text);
                        index = diff[0];
                        if (diff[1] <= 0)
                        {
                            textBox.Text = textBox.Text.Substring(0, index);
                            string tempInvalid = "";
                            for (int i = textBox.Text.Length; i < Mask.Length; i++)
                            {
                                tempInvalid += "!";
                            }
                            textBox.Text += tempInvalid;
                        }
                        else
                        {
                            offset = diff[1];
                            textBox.Text = textBox.Text.Substring(0, index) + textBox.Text.Substring(index + offset);
                        }
                    }
                    char[] inputChar = textBox.Text.ToCharArray();
                    char[] maskChar = Mask.Substring(0, inputChar.Length).ToCharArray();
                    string temp = "";
                    for (int i = 0; i < maskChar.Length; i++)
                    {
                        switch (maskChar[i])
                        {
                            case '0': //digits 0-9
                                if (inputChar[i] >= 48 && inputChar[i] <= 57)
                                {
                                    temp += Convert.ToString(inputChar[i]);
                                }
                                break;
                            case '9': //digits 0-9 and spaces
                                if ((inputChar[i] >= 48 && inputChar[i] <= 57) || inputChar[i] == 32)
                                {
                                    temp += Convert.ToString(inputChar[i]);
                                }
                                break;
                            case '#': //digits 0-9, spaces, and +/-
                                if ((inputChar[i] >= 48 && inputChar[i] <= 57) || inputChar[i] == 32 || inputChar[i] == 43 || inputChar[i] == 45)
                                {
                                    temp += Convert.ToString(inputChar[i]);
                                }
                                break;
                            case 'L': //letters A-Z and a-z
                                if ((inputChar[i] >= 65 && inputChar[i] <= 90) || (inputChar[i] >= 97 && inputChar[i] <= 122))
                                {
                                    temp += Convert.ToString(inputChar[i]);
                                }
                                break;
                            case '?': //letters A-Z, a-z, and spaces
                                if ((inputChar[i] >= 65 && inputChar[i] <= 90) || inputChar[i] == 32 || (inputChar[i] >= 97 && inputChar[i] <= 122))
                                {
                                    temp += Convert.ToString(inputChar[i]);
                                }
                                break;
                            case 'C': //letters A-Z, a-z, and digits 0-9
                                if (((inputChar[i] >= 65 && inputChar[i] <= 90) || (inputChar[i] >= 97 && inputChar[i] <= 122)) || (inputChar[i] >= 48 && inputChar[i] <= 57))
                                {
                                    temp += Convert.ToString(inputChar[i]);
                                }
                                break;
                            case 'c': //letters A-Z, a-z, digits 0-9, and spaces
                                if ((inputChar[i] >= 65 && inputChar[i] <= 90) || (inputChar[i] >= 97 && inputChar[i] <= 122) || (inputChar[i] >= 48 && inputChar[i] <= 57) || inputChar[i] == 32)
                                {
                                    temp += Convert.ToString(inputChar[i]);
                                }
                                break;
                            default:
                                if (inputChar[i] == maskChar[i])
                                {
                                    temp += Convert.ToString(inputChar[i]);
                                }
                                break;
                        }
                    }
                    textBox.Text = temp;
                    prevText = temp;
                    index = e.Changes.ToArray<TextChange>()[0].Offset;
                    if (e.Changes.ToArray<TextChange>()[0].AddedLength >= e.Changes.ToArray<TextChange>()[0].RemovedLength)
                    {
                        index += (e.Changes.ToArray<TextChange>()[0].AddedLength - e.Changes.ToArray<TextChange>()[0].RemovedLength);
                    }
                    textBox.CaretIndex = index;
                }

                
            }
            CheckValueChanged(textBox.Text);
            CheckValueInRange(textBox.Text);
        }

        public int[] FindDifference(string previous, string changed)
        {
            int index = -1;
            for (int i = 0; i < previous.Length; i++)
            {
                if (previous.ToCharArray()[i] != changed.ToCharArray()[i])
                {
                    index = i;
                    break;
                }
            }
            if (index == -1)
            {
                return new int[] { previous.Length, changed.Substring(previous.Length).Length };
            }
            else
            {
                return new int[] { index, (changed.LastIndexOf(previous.Substring(index)) - index) };
            }
        }

        void HalEditBox_OriginalTextUpdated()
        {
            CheckValueChanged(_textBox.Text);
        }

        void HalEditBox_RangeValueUpdated()
        {
            CheckValueInRange(_textBox.Text); 
        }

        private void CheckValueChanged(string currentText)
        {
            if (CheckForDirty)
            {
                if (!OriginalText.Equals(currentText))
                {
                    IsDirty = true;
                }
                else
                {
                    IsDirty = false;
                }
            }
        }

        private void CheckValueInRange(string currentText)
        {       
            if (TypeName != "System.String" && currentText != "")
            {
                var allowedTypes = new HashSet<string> { "System.Double", "System.Single", "System.Decimal", "System.Int16", "System.Int32", "System.Int64", "System.Byte", "System.UInt16", "System.UInt32", "System.UInt64" };
                if (!allowedTypes.Contains(TypeName))
                    return;

                MethodInfo mi = GetMethodInfoForValidTypeName();
                if (mi != null)
                {
                    object currentValue = mi.Invoke(null, new object[] { currentText });
                    if (Min == "")
                    {
                        if (TypeName == "System.Double")
                            Min = Double.MinValue.ToString("R", new CultureInfo("en-US", true));
                        else
                            Min = GetMinMaxValue("MinValue");
                    }

                    if (Max == "")
                    {
                        if (TypeName == "System.Double")
                            Max = Double.MaxValue.ToString("R", new CultureInfo("en-US", true));
                        else
                            Max = GetMinMaxValue("MaxValue");
                    }
                       
                    object minValue = mi.Invoke(null, new object[] { Min });
                    object maxValue = mi.Invoke(null, new object[] { Max });
                    if (currentValue != null && minValue != null && maxValue != null)
                    {
                        if (Comparer.DefaultInvariant.Compare(currentValue, minValue) < 0 || Comparer.DefaultInvariant.Compare(currentValue, maxValue) > 0)
                        {
                            if (SetBackToPreviousTextValueOnInvalidValue == true)
                            {
                                _textBox.Text = OriginalText;
                            }
                            else
                            {
                                _errorImage.Visibility = Visibility.Visible;
                                _errorImage.ToolTip = String.Format("Out of Range ( {0} , {1} )", Min, Max);
                            }
                        }
                        else
                        {
                            _errorImage.Visibility = Visibility.Collapsed;
                        }
                    }
                    else if (currentValue == null && minValue != null && maxValue != null)
                    {                        
                        if ((SetBackToPreviousTextValueOnInvalidValue == true) &&
                            ((currentText != "-") && (currentText != ".") && (currentText != "-."))) // If the user is in the process of entering a - or . to have a value like -3, we do not want to wipe it out, yet.
                        {
                            _textBox.Text = OriginalText;
                        }
                        else
                        {
                            _errorImage.Visibility = Visibility.Visible;
                            _errorImage.ToolTip = String.Format("Out of Range ( {0} , {1} )", Min, Max);
                        }
                    }

                    else
                    {
                        if (SetBackToPreviousTextValueOnInvalidValue == true)
                        {
                            _textBox.Text = OriginalText;
                        }
                        else
                        {

                            _errorImage.Visibility = Visibility.Visible;
                            _errorImage.ToolTip = _exceptionMessage;
                        }
                    }
                }                           
            }
        }

        private string GetMinMaxValue(string member)
        {        
            Type tp = Type.GetType(TypeName);
            return (tp.InvokeMember(member, BindingFlags.GetField, null, null, null, new CultureInfo("en-US", true))).ToString();
        }

        private MethodInfo GetMethodInfoForValidTypeName()
        {
            Type tp = Type.GetType(TypeName);
            MethodInfo mi = null;
            try
            {
                return mi = this.GetType().GetMethod("ChangeType").MakeGenericMethod(tp);
            }
            catch
            {
                _errorImage.Visibility = Visibility.Visible;
                _textBox.Background = Brushes.Red;
                _textBox.IsReadOnly = true;
                _errorImage.ToolTip = "Invalid TypeName";
                return null;
            }
        }
     
        public static T? ChangeType<T>(string value) where T : struct
        {
            try
            {
                return (T)TypeDescriptor.GetConverter(typeof(T)).ConvertFromString(value);
            }
            catch(Exception e)
            {
                _exceptionMessage = e.Message;
                return null;
            }
        }

        public void Select(int index, int length)
        {
            _textBox.Select(index, length);
        }

        public delegate void TextChangedHandler(object sender, TextChangedEventArgs e);
        public event TextChangedHandler TextChanged;

        private void _textBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.TextChanged != null)
                this.TextChanged(sender, e);
        }

        public delegate void OriginalTextEventHanlder();
        public event OriginalTextEventHanlder OriginalTextUpdated;
        public void OnOriginalTextUpdated()
        {
            if (OriginalTextUpdated != null)
                OriginalTextUpdated();
        }

        public delegate void RangeValueUpdatedEventHanlder();
        public event RangeValueUpdatedEventHanlder RangeValueUpdated;
        public void OnRangeValueUpdated()
        {
            if (RangeValueUpdated != null)
                RangeValueUpdated();
        }
       
        private void UserControl_GotFocus(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is HalEditBox)
                _textBox.Focus();
        }

        #region ValidationLogic
        // MLA: This Validation Logic is to bring the functionality of the SperryControlLibrary.TextBoxEx to wpf HalEditBox for those controls migrated from TextBoxEx

        //TODO: MLA 10/6/2011 commented out until HalEditBox_MouseDown is fully supported
        //public static extern int HideCaret(IntPtr handle);
        public enum FORMATS : int
        {
            UNSIGNED_INTEGER = 0,
            INTEGER = 1,
            UNSIGNED_FLOAT = 2,
            FLOAT = 3,
            OUTPUT_DESCRIPTION = 4,
            REGULAR = 5
        }

        #region Properties

        public static readonly DependencyProperty ValidationForTextBoxExEnabledProperty
        = DependencyProperty.Register("ValidationForTextBoxExEnabled", typeof(bool), typeof(HalEditBox), new FrameworkPropertyMetadata(false));

        public bool ValidationForTextBoxExEnabled
        {
            get 
            { 
                return (bool)GetValue(ValidationForTextBoxExEnabledProperty); 
            }
            set 
            { 
                SetValue(ValidationForTextBoxExEnabledProperty, value); 
            }
        }
        
        public bool HideCursor
        {
            get { return m_hideCursor; }
            set { m_hideCursor = value; }
        }

        public static readonly DependencyProperty FormatForValidationOfTextBoxExEnabledProperty
        = DependencyProperty.Register("FormatForValidationOfTextBoxExEnabled", typeof(int), typeof(HalEditBox), new FrameworkPropertyMetadata((int)FORMATS.REGULAR));

        public int FormatForValidationOfTextBoxExEnabled
        {
            get
            {
                return (int)GetValue(FormatForValidationOfTextBoxExEnabledProperty);
            }
            set
            {
                SetValue(FormatForValidationOfTextBoxExEnabledProperty, value);                
            }
        }
        #endregion Properties
        #region MemberVariables
        private bool m_hideCursor = false;
        private char[] m_carrOutputDescriptionFilter = { '\\', '/', ':', '*', '?', '<', '>', '.', '|', ',', '\'', '`', '\"' };
        private delegate bool ValidateChar(char c);
        private Dictionary<FORMATS, ValidateChar> m_formatCheckingMap = new Dictionary<FORMATS, ValidateChar>();
        #endregion MemberVariables
        
        #region Methods
        #region Validate
        public bool Validate()
        {
            return Validate(_textBox.Text);
        }
        public bool Validate(string textToValidate)
        {
            if (textToValidate == null)
            {
                return false;
            }
            foreach (char c in textToValidate)
            {
                if (!m_formatCheckingMap[(FORMATS)FormatForValidationOfTextBoxExEnabled](c))
                {
                    return false;
                }
            }
            return true;
        }
        #endregion Validate
        private bool ValidateCharacterForTextbox(char characterEnteredInTextbox)
        {
            bool eventHandled = false;
            if (ValidationForTextBoxExEnabled == true)
            {                
                // MLA 10/6/2011 - Don't need to worry about Backspace like old logic since 'OnPreviewTextInput' doesn't capture it
                if ((FORMATS)FormatForValidationOfTextBoxExEnabled == FORMATS.REGULAR)
                {
                    return eventHandled;
                }
                if (m_formatCheckingMap.ContainsKey((FORMATS)FormatForValidationOfTextBoxExEnabled))
                {
                    eventHandled = !m_formatCheckingMap[(FORMATS)FormatForValidationOfTextBoxExEnabled](characterEnteredInTextbox);
                }
            }
            return eventHandled;
        }
        
        private void HalEditBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (ValidationForTextBoxExEnabled == true)
            {
                if (_textBox.IsReadOnly && HideCursor)
                {
                    //TODO: MLA 10/6/2011 - wpf controls are not windows and do not have hwnd.
                    // As migrate other TextboxEx controls, will need to investigate further this logic and fix it.
                    // For now commented out since existing created control doesn't use this functionality.
                    // article to look at - http://social.msdn.microsoft.com/Forums/en-US/wpf/thread/cc6297db-6ed9-4d68-abe2-47769e06d93a
                    
                    //HideCaret(((Control)sender).Handle);
                }
            }
        }

        private bool IsUnsignedInteger(char cInput)
        {
            if (char.IsDigit(cInput))
            {
                return true;
            }
            return false;
        }
        private bool IsInteger(char cInput)
        {
            if (char.IsDigit(cInput))
            {
                return true;
            }
            if (cInput == '-')
            {
                if (_textBox.Text.Length == 0)
                {
                    return true;
                }
                else
                {
                    return (_textBox.Text[0] != '-' && _textBox.SelectionStart == 0);
                }
            }
            return false;
        }
        private bool IsUnsignedFloat(char cInput)
        {
            bool bGiveMeThisChar = false;
            if (cInput != '.')
            {
                if (char.IsDigit(cInput))
                {
                    bGiveMeThisChar = true;
                }
            }
            else
            {
                int nDot = 0;
                for (int nIndex = 0; nIndex < _textBox.Text.Length; nIndex++)
                {
                    if (_textBox.Text[nIndex] == '.')
                    {
                        nDot++;
                        break;
                    }
                }
                if (nDot == 0)
                {
                    bGiveMeThisChar = true;
                }
            }
            return bGiveMeThisChar;
        }
        private bool IsFloat(char cInput)
        {
            if (cInput != '-')
            {
                return IsUnsignedFloat(cInput);
            }
            else
            {
                if (_textBox.Text.Length == 0)
                {
                    return true;
                }
                else
                {
                    return (_textBox.Text[0] != '-' && _textBox.SelectionStart == 0);
                }
            }
        }
        private bool IsOutputDescription(char c)
        {
            foreach (char cFilter in m_carrOutputDescriptionFilter)
            {
                if (c == cFilter)
                {
                    return false;
                }
            }
            return true;
        }
        private void CommandExecuted(object sender, RoutedEventArgs e)
        {
            if ((e as ExecutedRoutedEventArgs).Command == ApplicationCommands.Paste)
            {   
                //TODO: MLA - VI. 125568: Need to investigate for TextBoxEx carried over code and non OUTPUT_DESCRIPTION case.
                // Validate doesn't work for cases like FLOAT. We could redirect to CheckValueInRange, but will need to investigate further
                if ((ValidationForTextBoxExEnabled == true) &&
                    (FormatForValidationOfTextBoxExEnabled == (int)FORMATS.OUTPUT_DESCRIPTION))
                {                    
                    if (Validate() == false)
                    {
                        _textBox.Text = OriginalText;
                        e.Handled = true;
                    }
                    
                }               
            }
        }

        private void CommandPreviewExecuted(object sender, RoutedEventArgs e)
        {
            // MLA 2/9/2012- This is what you have to do to capture copy/paste events
            // We do this because we handled catching 'invalid' characters for editbox in the 'OnPreviewTextInput'.
            // 'OnPreviewTextInput' is not invoked when doing a paste.  
            if ((e as ExecutedRoutedEventArgs).Command == ApplicationCommands.Paste)
            {
                OriginalText = _textBox.Text;
            }

        }
        
        #endregion Methods                

        #endregion ValidationLogic
    }
}
