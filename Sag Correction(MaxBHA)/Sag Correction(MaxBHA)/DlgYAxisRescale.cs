using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sag_Correction_MaxBHA
{

    public partial class DlgYAxisRescale : Form
    {
        public DlgYAxisRescale()
        {
            InitializeComponent();
        }

        public void GetData()
        {
            this.textBox3.Text = this.defaultYMax.ToString("0.00");
            this.textBox4.Text = this.defaultYMin.ToString("0.00");
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            this.textBox1.ReadOnly = true;
            this.textBox1.Text = "";
            this.textBox2.ReadOnly = true;
            this.textBox2.Text = "";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            this.textBox1.ReadOnly = false;
            this.textBox2.ReadOnly = false;
        }

        public SetData setData;

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!DefaultY.Checked)
                    this.setData(double.Parse(this.textBox1.Text), double.Parse(this.textBox2.Text), this.DefaultY.Checked);
                else
                    this.setData(double.Parse(this.textBox3.Text), double.Parse(this.textBox4.Text), this.DefaultY.Checked);
            }
            catch
            {
                MessageBox.Show("Input proper Y axis value", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}