using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using C1.C1Excel;

namespace Sag_Correction_MaxBHA
{
    public partial class DlgExportExcel : Form
    {
        string _fileName;
        string _pathName; 

        public string FileName
        { 
            set 
            { 
                _fileName = value;
                _pathName = Path.GetDirectoryName(value);
            }
        }

        public string Message
        {
            set { textMessage.AppendText(value); }
        }

        public DlgExportExcel()
        {
            InitializeComponent();
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            Hide();
            try
            {
                System.Diagnostics.Process.Start("Explorer.exe ", _pathName);
                Close();
            }
            catch
            {
                Show();
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            Hide();
            try
            {
                System.Diagnostics.Process.Start(_fileName);
                Close();
            }
            catch
            {
                Show();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
