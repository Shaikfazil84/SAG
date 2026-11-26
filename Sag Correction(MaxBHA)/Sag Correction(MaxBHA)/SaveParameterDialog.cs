using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sag_Correction_MaxBHA
{
    public partial class SaveParameterDialog : Form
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
        public List<InputParameters> ParameterList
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

        public SaveParameterDialog()
        {
            InitializeComponent();
        }

        private void SaveParameterDialog_Load(object sender, EventArgs e)
        {
            tbxFile.Text = _fileName;
            tbxDirectory.Text = _desc;

            lbxFiles.Items.Clear();
            foreach (InputParameters par in _parList)
            {
                lbxFiles.Items.Add(par.Name);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (tbxFile.Text.Length > 0)
            {
                _fileName = tbxFile.Text;

                if (lbxFiles.Items.Contains(tbxFile.Text))
                {
                    DialogResult res = MessageBox.Show(_fileName + " already exists.  Do you want to replace the existing file?", "Parameter", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (res == DialogResult.Yes)
                    {
                        DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                else
                {
                    DialogResult = DialogResult.OK;
                    this.Close();
                }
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
                tbxFile.Text = lbxFiles.Text;
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            string strHelpFile = Sperry.Utilities.SperryUtils.GetInsitePath() + "\\Bin\\Sag_Correction_(MaxBHA).chm";
            Help.ShowHelp(this, strHelpFile, HelpNavigator.Topic, "Save_Input_Parameters_Dialog.htm");
        }
    }
}
