using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sag_Correction_MaxBHA
{
    public partial class LoadParameterDialog : Form
    {
        string _desc = "";
        List<InputParameters> _parList = new List<InputParameters>();
        string _fileName = "";

        public string DrillstringDescription
        {
            get
            {
                return _desc;
            }
            set
            {
                _desc = value;
            }
        }
        public List<InputParameters> ParametersList
        {
            get
            {
                return _parList;
            }
            set
            {
                _parList = value;
            }
        }
        public string FileName
        {
            get
            {
                return _fileName;
            }
            set
            {
                _fileName = value;
            }
        }

        public LoadParameterDialog()
        {
            InitializeComponent();
        }

        private void LoadParameterDialog_Load(object sender, EventArgs e)
        {
            tbxDirectory.Text = _desc;
            tbxFileName.Text = _fileName;

            lbxFiles.Items.Clear();
            foreach (InputParameters par in _parList)
            {
                lbxFiles.Items.Add(par.Name);
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            _fileName = tbxFileName.Text;

            if (lbxFiles.Items.Contains(_fileName))
            {
                DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbxFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbxFiles.SelectedIndex > -1)
            {
                tbxFileName.Text = lbxFiles.Text;
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            string strHelpFile = Sperry.Utilities.SperryUtils.GetInsitePath() + "\\Bin\\Sag_Correction_(MaxBHA).chm";
            Help.ShowHelp(this, strHelpFile, HelpNavigator.Topic, "Load_Input_Parameters_Dialog.htm");
        }
    }
}
