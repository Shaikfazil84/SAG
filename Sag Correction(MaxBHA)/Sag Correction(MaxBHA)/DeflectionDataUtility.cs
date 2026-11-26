using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sag_Correction_MaxBHA
{
    public partial class DeflectionDataUtility : Form
    {
        private bool applyToAll = false;
        public bool ApplyToAll
        {
            get { return applyToAll; }
        }

        private double value = 0.0;
        public double Value
        {
            get { return value; }
        }

        private SelectionEnum selection = SelectionEnum.UsePrevious;
        public SelectionEnum Selection
        {
            get { return selection; }
        }

        public DeflectionDataUtility(double currentDepth, double preDepth, double preValue)
        {
            InitializeComponent();

            this.lblPrompt.Text = lblPrompt.Text.Replace("(Depth)", currentDepth.ToString("0.00"));

            this.rbPrev.Text = rbPrev.Text.Replace("(Depth)", preDepth.ToString("0.00"));

            this.tbxPrev.Text = preValue.ToString("0");
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (this.rbPrev.Checked)
            {
                value = double.Parse(this.tbxPrev.Text);
                selection = SelectionEnum.UsePrevious;
            }
            else if (this.rbDefl.Checked)
            {
                try
                {
                    value = double.Parse(this.tbxDefl.Text);
                }
                catch
                {
                    value = 0;
                    MessageBox.Show("Wrong input data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                selection = SelectionEnum.UserEntered;
            }
            else if (this.rbZero.Checked)
            {
                value = 0;
                selection = SelectionEnum.Zero;
            }

            DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            applyToAll = true;

            btnOK_Click(sender, e);
        }

        public enum SelectionEnum
        {
            UsePrevious,
            UserEntered,
            Zero,
        }
    }
}