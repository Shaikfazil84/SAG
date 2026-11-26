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
    /// Interaction logic for ComboBoxAutoCompletet.xaml
    /// </summary>
    public partial class HalAutoCompleteComboBox : ComboBox
    {
        private List<string> m_FilteredItems = new List<string>();
        public HalAutoCompleteComboBox()
        {
            InitializeComponent();
        }
        protected override void OnItemsSourceChanged(System.Collections.IEnumerable oldValue, System.Collections.IEnumerable newValue)
        {
            base.OnItemsSourceChanged(oldValue, newValue);
            m_FilteredItems.Clear();
            string[] items = new string[this.Items.Count];
            this.Items.CopyTo(items, 0);
            m_FilteredItems.AddRange(items);
        }
        protected override void OnKeyUp(KeyEventArgs e)
        {
            TextBox textBox = ((TextBox)this.GetTemplateChild("PART_EditableTextBox"));
            if ((e.Key == Key.Back || e.Key == Key.Delete) && string.IsNullOrEmpty(textBox.Text))
            {
                base.OnKeyUp(e);
                return;
            }
            m_FilteredItems.Clear();
            string[] items = new string[this.Items.Count];
            this.Items.CopyTo(items, 0);
            m_FilteredItems.AddRange(items);
            m_FilteredItems = m_FilteredItems.FindAll(delegate(string s) { return s.ToString().ToLower().StartsWith(textBox.Text.ToLower()); });

            if (m_FilteredItems.Count == 0)
            {
                textBox.Undo();
                e.Handled = true;
            }
            base.OnKeyUp(e);
        }
        private void textBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = ((TextBox)this.GetTemplateChild("PART_EditableTextBox"));
            if (textBox == null || !string.IsNullOrEmpty(textBox.Text))
            {
                if (!(this.Items.Contains(textBox.Text) || this.Items.Contains(this.Text)) && !this.IsDropDownOpen)
                {
                    if (m_FilteredItems.Count > 0)
                    {
                        textBox.Text = m_FilteredItems[0].ToString();
                    }
                    else
                    {
                        textBox.Text = "";
                    }
                }
            }
            base.OnLostFocus(e);
        }

        private void myCombo_Loaded(object sender, RoutedEventArgs e)
        {
            TextBox textBox = ((TextBox)this.GetTemplateChild("PART_EditableTextBox"));
            if (textBox != null)
                textBox.LostFocus += new RoutedEventHandler(textBox_LostFocus);
        }
    }
}
