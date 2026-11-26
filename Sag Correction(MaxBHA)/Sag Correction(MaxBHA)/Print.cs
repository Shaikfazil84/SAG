using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing.Printing;
using GenericBHAModel;
using System.Text;
using System.Collections.Generic;
using Halliburton.INSITE.ClassAdi;

namespace Sag_Correction_MaxBHA
{
    //public delegate void PrintInfoEventHandler(object sender, PrintInfoArgs e);
    /// <summary>
    /// Summary description for Print.
    /// </summary>
    public class frmPrint : System.Windows.Forms.Form
    {
        #region Control Variables
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.GroupBox grpComment;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox tbComment;
        private Button help;
        private TabControl tabControl;
        private TabPage tabpGeneral;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox groupBox10;
        private Button bntExport;
        private TabPage tabpSurvey;
        private Panel panel3;
        private GroupBox grbSurveyParameters;
        private GroupBox grbSurveyToolInfo;
        private Button btnExportSurCorrection;
        private GroupBox groupBox13;
        private Button btnExportSurveyCorrection;
        private Panel panel16;
        private GroupBox grbSurveyHoleGeo;
        internal GroupBox grpSurveyGraphs;
        private Panel panel1;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private GroupBox grpGraphPreview;
        private PictureBox pbGraphPreview;
        private Label label1;
        private IContainer components;

        public class DatasetKeys
        {
            public string sWell;
            public short nRun;
            public string sRecord;
            public string sDesc;

            public DatasetKeys(string well, short run, string record, string description)
            {
                sWell = well;
                nRun = run;
                sRecord = record;
                sDesc = description;
            }
            public override string ToString()
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(sWell);
                sb.Append("|");
                sb.Append(nRun.ToString());
                sb.Append("|");
                sb.Append(sRecord);
                sb.Append("|");
                sb.Append(sDesc);

                return sb.ToString();
            }
        }

        //public event PrintInfoEventHandler GatherPrintInfo;
        #endregion


        private frmPrint()  //, string well, string description, string server, object sender
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrint));
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.grpComment = new System.Windows.Forms.GroupBox();
            this.tbComment = new System.Windows.Forms.TextBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.help = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabpGeneral = new System.Windows.Forms.TabPage();
            this.tabpSurvey = new System.Windows.Forms.TabPage();
            this.groupBox13 = new System.Windows.Forms.GroupBox();
            this.btnExportSurveyCorrection = new System.Windows.Forms.Button();
            this.panel16 = new System.Windows.Forms.Panel();
            this.grbSurveyToolInfo = new System.Windows.Forms.GroupBox();
            this.grbSurveyParameters = new System.Windows.Forms.GroupBox();
            this.grbSurveyHoleGeo = new System.Windows.Forms.GroupBox();
            this.grpSurveyGraphs = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.grpGraphPreview = new System.Windows.Forms.GroupBox();
            this.pbGraphPreview = new System.Windows.Forms.PictureBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.bntExport = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnExportSurCorrection = new System.Windows.Forms.Button();
            this.grpComment.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabpGeneral.SuspendLayout();
            this.tabpSurvey.SuspendLayout();
            this.groupBox13.SuspendLayout();
            this.panel16.SuspendLayout();
            this.grpSurveyGraphs.SuspendLayout();
            this.panel1.SuspendLayout();
            this.grpGraphPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGraphPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(511, 433);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 24);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPreview.Location = new System.Drawing.Point(163, 433);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(96, 24);
            this.btnPreview.TabIndex = 12;
            this.btnPreview.Text = "P&review";
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // grpComment
            // 
            this.grpComment.Controls.Add(this.tbComment);
            this.grpComment.Location = new System.Drawing.Point(8, 3);
            this.grpComment.Name = "grpComment";
            this.grpComment.Size = new System.Drawing.Size(413, 392);
            this.grpComment.TabIndex = 1;
            this.grpComment.TabStop = false;
            this.grpComment.Text = "Report Comments";
            // 
            // tbComment
            // 
            this.tbComment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbComment.Location = new System.Drawing.Point(3, 16);
            this.tbComment.Multiline = true;
            this.tbComment.Name = "tbComment";
            this.tbComment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbComment.Size = new System.Drawing.Size(407, 373);
            this.tbComment.TabIndex = 0;
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrint.Location = new System.Drawing.Point(47, 433);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(96, 24);
            this.btnPrint.TabIndex = 11;
            this.btnPrint.Text = "&Print";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // help
            // 
            this.help.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.help.Location = new System.Drawing.Point(395, 433);
            this.help.Name = "help";
            this.help.Size = new System.Drawing.Size(96, 24);
            this.help.TabIndex = 14;
            this.help.Text = "Help";
            this.help.UseVisualStyleBackColor = true;
            this.help.Click += new System.EventHandler(this.help_Click);
            // 
            // tabControl
            // 
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.tabpGeneral);
            this.tabControl.Controls.Add(this.tabpSurvey);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(655, 427);
            this.tabControl.TabIndex = 26;
            // 
            // tabpGeneral
            // 
            this.tabpGeneral.Controls.Add(this.grpComment);
            this.tabpGeneral.Location = new System.Drawing.Point(4, 22);
            this.tabpGeneral.Name = "tabpGeneral";
            this.tabpGeneral.Padding = new System.Windows.Forms.Padding(3);
            this.tabpGeneral.Size = new System.Drawing.Size(647, 401);
            this.tabpGeneral.TabIndex = 0;
            this.tabpGeneral.Text = "General";
            this.tabpGeneral.UseVisualStyleBackColor = true;
            // 
            // tabpSurvey
            // 
            this.tabpSurvey.Controls.Add(this.groupBox13);
            this.tabpSurvey.Controls.Add(this.panel16);
            this.tabpSurvey.Controls.Add(this.grbSurveyHoleGeo);
            this.tabpSurvey.Controls.Add(this.grpSurveyGraphs);
            this.tabpSurvey.Controls.Add(this.grpGraphPreview);
            this.tabpSurvey.Location = new System.Drawing.Point(4, 22);
            this.tabpSurvey.Name = "tabpSurvey";
            this.tabpSurvey.Size = new System.Drawing.Size(647, 401);
            this.tabpSurvey.TabIndex = 6;
            this.tabpSurvey.Text = "Survey Correction";
            this.tabpSurvey.UseVisualStyleBackColor = true;
            // 
            // groupBox13
            // 
            this.groupBox13.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox13.Controls.Add(this.btnExportSurveyCorrection);
            this.groupBox13.Location = new System.Drawing.Point(375, 180);
            this.groupBox13.Name = "groupBox13";
            this.groupBox13.Size = new System.Drawing.Size(264, 51);
            this.groupBox13.TabIndex = 41;
            this.groupBox13.TabStop = false;
            this.groupBox13.Text = "Survey Correction Data";
            // 
            // btnExportSurveyCorrection
            // 
            this.btnExportSurveyCorrection.Location = new System.Drawing.Point(25, 19);
            this.btnExportSurveyCorrection.Name = "btnExportSurveyCorrection";
            this.btnExportSurveyCorrection.Size = new System.Drawing.Size(214, 23);
            this.btnExportSurveyCorrection.TabIndex = 23;
            this.btnExportSurveyCorrection.Text = "Export Data to Excel";
            this.btnExportSurveyCorrection.UseVisualStyleBackColor = true;
            this.btnExportSurveyCorrection.Click += new System.EventHandler(this.btnExportSurveyCorrection_Click);
            // 
            // panel16
            // 
            this.panel16.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel16.Controls.Add(this.grbSurveyToolInfo);
            this.panel16.Controls.Add(this.grbSurveyParameters);
            this.panel16.Location = new System.Drawing.Point(189, 6);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(180, 225);
            this.panel16.TabIndex = 40;
            // 
            // grbSurveyToolInfo
            // 
            this.grbSurveyToolInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbSurveyToolInfo.Location = new System.Drawing.Point(0, 121);
            this.grbSurveyToolInfo.Name = "grbSurveyToolInfo";
            this.grbSurveyToolInfo.Size = new System.Drawing.Size(180, 104);
            this.grbSurveyToolInfo.TabIndex = 26;
            this.grbSurveyToolInfo.TabStop = false;
            this.grbSurveyToolInfo.Text = "Tool Info";
            // 
            // grbSurveyParameters
            // 
            this.grbSurveyParameters.Dock = System.Windows.Forms.DockStyle.Top;
            this.grbSurveyParameters.Location = new System.Drawing.Point(0, 0);
            this.grbSurveyParameters.Name = "grbSurveyParameters";
            this.grbSurveyParameters.Size = new System.Drawing.Size(180, 121);
            this.grbSurveyParameters.TabIndex = 28;
            this.grbSurveyParameters.TabStop = false;
            this.grbSurveyParameters.Text = "Survey Parameters";
            // 
            // grbSurveyHoleGeo
            // 
            this.grbSurveyHoleGeo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.grbSurveyHoleGeo.Location = new System.Drawing.Point(3, 6);
            this.grbSurveyHoleGeo.Name = "grbSurveyHoleGeo";
            this.grbSurveyHoleGeo.Size = new System.Drawing.Size(180, 225);
            this.grbSurveyHoleGeo.TabIndex = 39;
            this.grbSurveyHoleGeo.TabStop = false;
            this.grbSurveyHoleGeo.Text = "Hole Geometry";
            // 
            // grpSurveyGraphs
            // 
            this.grpSurveyGraphs.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSurveyGraphs.Controls.Add(this.panel1);
            this.grpSurveyGraphs.Location = new System.Drawing.Point(375, 6);
            this.grpSurveyGraphs.Name = "grpSurveyGraphs";
            this.grpSurveyGraphs.Size = new System.Drawing.Size(264, 171);
            this.grpSurveyGraphs.TabIndex = 38;
            this.grpSurveyGraphs.TabStop = false;
            this.grpSurveyGraphs.Text = "Graphs";
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.checkBox1);
            this.panel1.Controls.Add(this.checkBox2);
            this.panel1.Controls.Add(this.checkBox3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 16);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(258, 152);
            this.panel1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Schematic";
            this.label1.MouseLeave += new System.EventHandler(this.CheckBoxGraph_MouseLeave);
            this.label1.MouseEnter += new System.EventHandler(this.CheckBoxGraph_MouseEnter);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Checked = true;
            this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox1.Enabled = false;
            this.checkBox1.Location = new System.Drawing.Point(3, 3);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(76, 17);
            this.checkBox1.TabIndex = 10;
            this.checkBox1.Text = "Schematic";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.MouseLeave += new System.EventHandler(this.CheckBoxGraph_MouseLeave);
            this.checkBox1.MouseEnter += new System.EventHandler(this.CheckBoxGraph_MouseEnter);
            this.checkBox1.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.Checked = true;
            this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox2.Location = new System.Drawing.Point(3, 21);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(104, 24);
            this.checkBox2.TabIndex = 0;
            this.checkBox2.Text = "Inclination";
            this.checkBox2.MouseLeave += new System.EventHandler(this.CheckBoxGraph_MouseLeave);
            this.checkBox2.MouseEnter += new System.EventHandler(this.CheckBoxGraph_MouseEnter);
            this.checkBox2.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // checkBox3
            // 
            this.checkBox3.Checked = true;
            this.checkBox3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox3.Location = new System.Drawing.Point(3, 45);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(104, 24);
            this.checkBox3.TabIndex = 1;
            this.checkBox3.Text = "TVD";
            this.checkBox3.Visible = false;
            this.checkBox3.MouseLeave += new System.EventHandler(this.CheckBoxGraph_MouseLeave);
            this.checkBox3.MouseEnter += new System.EventHandler(this.CheckBoxGraph_MouseEnter);
            this.checkBox3.CheckedChanged += new System.EventHandler(this.CheckBox_CheckedChanged);
            // 
            // grpGraphPreview
            // 
            this.grpGraphPreview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.grpGraphPreview.Controls.Add(this.pbGraphPreview);
            this.grpGraphPreview.Location = new System.Drawing.Point(7, 234);
            this.grpGraphPreview.Name = "grpGraphPreview";
            this.grpGraphPreview.Size = new System.Drawing.Size(634, 162);
            this.grpGraphPreview.TabIndex = 37;
            this.grpGraphPreview.TabStop = false;
            this.grpGraphPreview.Text = "Graph Preview";
            // 
            // pbGraphPreview
            // 
            this.pbGraphPreview.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbGraphPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbGraphPreview.Location = new System.Drawing.Point(3, 16);
            this.pbGraphPreview.Name = "pbGraphPreview";
            this.pbGraphPreview.Size = new System.Drawing.Size(628, 143);
            this.pbGraphPreview.TabIndex = 0;
            this.pbGraphPreview.TabStop = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(0, 0);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(180, 125);
            this.groupBox4.TabIndex = 26;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Tool Info";
            // 
            // groupBox5
            // 
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox5.Location = new System.Drawing.Point(0, 125);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(180, 100);
            this.groupBox5.TabIndex = 27;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Whirl Parameters";
            // 
            // groupBox10
            // 
            this.groupBox10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox10.Location = new System.Drawing.Point(0, 0);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Size = new System.Drawing.Size(180, 225);
            this.groupBox10.TabIndex = 26;
            this.groupBox10.TabStop = false;
            this.groupBox10.Text = "Tool Info";
            // 
            // bntExport
            // 
            this.bntExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.bntExport.Location = new System.Drawing.Point(279, 433);
            this.bntExport.Name = "bntExport";
            this.bntExport.Size = new System.Drawing.Size(96, 24);
            this.bntExport.TabIndex = 27;
            this.bntExport.Text = "&Export";
            this.bntExport.Click += new System.EventHandler(this.bntExport_Click);
            // 
            // panel3
            // 
            this.panel3.AutoScroll = true;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 16);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(258, 152);
            this.panel3.TabIndex = 2;
            // 
            // btnExportSurCorrection
            // 
            this.btnExportSurCorrection.Location = new System.Drawing.Point(25, 19);
            this.btnExportSurCorrection.Name = "btnExportSurCorrection";
            this.btnExportSurCorrection.Size = new System.Drawing.Size(214, 23);
            this.btnExportSurCorrection.TabIndex = 23;
            this.btnExportSurCorrection.Text = "Export Data to Excel";
            this.btnExportSurCorrection.UseVisualStyleBackColor = true;
            this.btnExportSurCorrection.Click += new System.EventHandler(this.btnExportSurCorrection_Click);
            // 
            // frmPrint
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.ClientSize = new System.Drawing.Size(655, 465);
            this.Controls.Add(this.bntExport);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.help);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.btnPrint);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(250, 400);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPrint";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Print";
            this.Load += new System.EventHandler(this.frmPrint_Load);
            this.grpComment.ResumeLayout(false);
            this.grpComment.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabpGeneral.ResumeLayout(false);
            this.tabpSurvey.ResumeLayout(false);
            this.groupBox13.ResumeLayout(false);
            this.panel16.ResumeLayout(false);
            this.grpSurveyGraphs.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grpGraphPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbGraphPreview)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private SagCorrection MainWnd = null;

        public frmPrint(SagCorrection mainWnd, bool isBasicMode)
            : this()
        {
            MainWnd = mainWnd;

            if (isBasicMode)
                this.Text = "Print - Basic Mode";
            else
                this.Text = "Print - Advanced Mode";

            mainWnd.LoadComment();
            tbComment.Text = mainWnd.comment;

            grpSurveyGraphs.Tag = mainWnd.SurveyDescription;
            grbSurveyHoleGeo.Tag = mainWnd.SurveyDescription;
            grbSurveyToolInfo.Tag = mainWnd.SurveyDescription;
            grbSurveyParameters.Tag = mainWnd.SurveyDescription;
        }

        private void DisplayDescriptionParameters(string record, List<Parameter> parameters, GroupBox groupBox)
        {
            DisplayDescriptionParameters(record, parameters, groupBox, false);
        }

        private void DisplayDescriptionParameters(string record, List<Parameter> parameters, GroupBox groupBox, bool isToolPara)
        {
            string description = (string)groupBox.Tag;
            parameters = MainWnd.ReadParametersFromInSite(record, parameters, description, isToolPara);

            for (int i = parameters.Count - 1; i >= 0; i--)
            {
                Label labelName = new Label();
                labelName.Text = parameters[i].DisplayName;
                labelName.Width = 150;
                labelName.Location = new Point(5, 20 + i * 20);

                Label labelValue = new Label();
                labelValue.Text = parameters[i].Value;
                labelValue.Width = 200;
                labelValue.Location = new Point(105, 20 + i * 20);

                groupBox.Controls.Add(labelValue);
                groupBox.Controls.Add(labelName);
            }
        }

        private void DisplayDescriptionParameters(string record, List<Parameter> parameters, Panel panel, bool isToolPara)
        {
            string description = (string)panel.Tag;
            parameters = MainWnd.ReadParametersFromInSite(record, parameters, description, isToolPara);

            for (int i = parameters.Count - 1; i >= 0; i--)
            {
                Label labelName = new Label();
                labelName.Text = parameters[i].DisplayName;
                labelName.Width = 150;
                labelName.Location = new Point(5, 5 + i * 20);

                Label labelValue = new Label();
                labelValue.Text = parameters[i].Value;
                labelValue.Width = 200;
                labelValue.Location = new Point(105, 5 + i * 20);
                labelValue.AutoSize = true;

                panel.Controls.Add(labelValue);
                panel.Controls.Add(labelName);
            }
        }

        private void DisplayHoleSizeParameters(int startPos, GroupBox groupBox)
        {
            List<Parameter> parameters = new List<Parameter>();
            parameters.Add(new Parameter("Hole Number:", "Hole Number", AdiVariable.VariableType.VT_STRING));

            //parameters.Add(new Parameter("Hole Depth 5(" + MainWnd.GetUnitName("Depth") + "):",
            //    "Hole Depth5", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            //parameters.Add(new Parameter("Hole Size 5(" + MainWnd.GetUnitName("Bit diameter") + "):",
            //    "Hole Diameter5", AdiVariable.VariableType.VT_DOUBLE));
            //parameters.Add(new Parameter("WOB 5(" + MainWnd.GetUnitName("Hook weights") + "):",
            //    "Hole MudWeight5", AdiVariable.VariableType.VT_DOUBLE));
            //parameters.Add(new Parameter("Hole Depth 4(" + MainWnd.GetUnitName("Depth") + "):",
            //    "Hole Depth4", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            //parameters.Add(new Parameter("Hole Size 4(" + MainWnd.GetUnitName("Bit diameter") + "):",
            //    "Hole Diameter4", AdiVariable.VariableType.VT_DOUBLE));
            //parameters.Add(new Parameter("WOB 4(" + MainWnd.GetUnitName("Hook weights") + "):",
            //    "Hole MudWeight4", AdiVariable.VariableType.VT_DOUBLE));
            //parameters.Add(new Parameter("Hole Depth 3(" + MainWnd.GetUnitName("Depth") + "):",
            //    "Hole Depth3", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            //parameters.Add(new Parameter("Hole Size 3(" + MainWnd.GetUnitName("Bit diameter") + "):",
            //    "Hole Diameter3", AdiVariable.VariableType.VT_DOUBLE));
            //parameters.Add(new Parameter("WOB 3(" + MainWnd.GetUnitName("Hook weights") + "):",
            //    "Hole MudWeight3", AdiVariable.VariableType.VT_DOUBLE));
            //parameters.Add(new Parameter("Hole Depth 2(" + MainWnd.GetUnitName("Depth") + "):",
            //    "Hole Depth2", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            //parameters.Add(new Parameter("Hole Size 2(" + MainWnd.GetUnitName("Bit diameter") + "):",
            //    "Hole Diameter2", AdiVariable.VariableType.VT_DOUBLE));
            //parameters.Add(new Parameter("WOB 2(" + MainWnd.GetUnitName("Hook weights") + "):",
            //    "Hole MudWeight2", AdiVariable.VariableType.VT_DOUBLE));
            parameters.Add(new Parameter("Hole Depth 1(" + MainWnd.GetUnitName("Depth") + "):",
                "Hole Depth1", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            parameters.Add(new Parameter("Hole Size 1(" + MainWnd.GetUnitName("Bit diameter") + "):",
                "Hole Diameter1", AdiVariable.VariableType.VT_DOUBLE));
            parameters.Add(new Parameter("WOB 1(" + MainWnd.GetUnitName("Hook weights") + "):",
                "Hole MudWeight1", AdiVariable.VariableType.VT_DOUBLE));

            parameters = MainWnd.ReadParametersFromInSite("MaxBHA Geometry", parameters, (string)groupBox.Tag);

            if (parameters.Count <= 0)
                return;

            HorizontalDivider horizontalDivider = new HorizontalDivider();
            horizontalDivider.Width = 170;
            horizontalDivider.Height = 2;
            horizontalDivider.Location = new Point(5, (++startPos) * 20 + 10);
            groupBox.Controls.Add(horizontalDivider);

            Label lab1 = new Label();
            lab1.Text = "Dist(" + MainWnd.GetUnitName("Depth") + ")";
            lab1.Width = 55;
            lab1.Height = 20;
            lab1.Location = new Point(5, (++startPos) * 20);
            groupBox.Controls.Add(lab1);

            lab1 = new Label();
            lab1.Text = "Hole(" + MainWnd.GetUnitName("Bit diameter") + ")";
            lab1.Width = 55;
            lab1.Height = 20;
            lab1.Location = new Point(5 + 55, (startPos) * 20);
            groupBox.Controls.Add(lab1);

            lab1 = new Label();
            lab1.Text = "WOB(" + MainWnd.GetUnitName("Hook weights") + ")";
            lab1.Width = 60;
            lab1.Height = 20;
            lab1.Location = new Point(5 + 110, (startPos) * 20);
            groupBox.Controls.Add(lab1);

            for (int i = 1; i <= 5; i++)
            {
                if (i == 2)
                {
                    parameters.Clear();
                    parameters.Add(new Parameter("Hole Depth 2(" + MainWnd.GetUnitName("Depth") + "):",
                        "Hole Depth2", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
                    parameters.Add(new Parameter("Hole Size 2(" + MainWnd.GetUnitName("Bit diameter") + "):",
                        "Hole Diameter2", AdiVariable.VariableType.VT_DOUBLE));
                    parameters.Add(new Parameter("WOB 2(" + MainWnd.GetUnitName("Hook weights") + "):",
                        "Hole MudWeight2", AdiVariable.VariableType.VT_DOUBLE));
                    parameters = MainWnd.ReadParametersFromInSite("MaxBHA Geometry", parameters, (string)groupBox.Tag);
                }
                else if (i == 3)
                {
                    parameters.Clear();
                    parameters.Add(new Parameter("Hole Depth 3(" + MainWnd.GetUnitName("Depth") + "):",
                        "Hole Depth3", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
                    parameters.Add(new Parameter("Hole Size 3(" + MainWnd.GetUnitName("Bit diameter") + "):",
                        "Hole Diameter3", AdiVariable.VariableType.VT_DOUBLE));
                    parameters.Add(new Parameter("WOB 3(" + MainWnd.GetUnitName("Hook weights") + "):",
                        "Hole MudWeight3", AdiVariable.VariableType.VT_DOUBLE));
                    parameters = MainWnd.ReadParametersFromInSite("MaxBHA Geometry", parameters, (string)groupBox.Tag);
                }
                else if (i == 4)
                {
                    parameters.Clear();
                    parameters.Add(new Parameter("Hole Depth 4(" + MainWnd.GetUnitName("Depth") + "):",
                        "Hole Depth4", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
                    parameters.Add(new Parameter("Hole Size 4(" + MainWnd.GetUnitName("Bit diameter") + "):",
                        "Hole Diameter4", AdiVariable.VariableType.VT_DOUBLE));
                    parameters.Add(new Parameter("WOB 4(" + MainWnd.GetUnitName("Hook weights") + "):",
                        "Hole MudWeight4", AdiVariable.VariableType.VT_DOUBLE));
                    parameters = MainWnd.ReadParametersFromInSite("MaxBHA Geometry", parameters, (string)groupBox.Tag);
                }
                else if (i == 5)
                {
                    parameters.Clear();
                    parameters.Add(new Parameter("Hole Depth 5(" + MainWnd.GetUnitName("Depth") + "):",
                        "Hole Depth5", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
                    parameters.Add(new Parameter("Hole Size 5(" + MainWnd.GetUnitName("Bit diameter") + "):",
                        "Hole Diameter5", AdiVariable.VariableType.VT_DOUBLE));
                    parameters.Add(new Parameter("WOB 5(" + MainWnd.GetUnitName("Hook weights") + "):",
                        "Hole MudWeight5", AdiVariable.VariableType.VT_DOUBLE));
                    parameters = MainWnd.ReadParametersFromInSite("MaxBHA Geometry", parameters, (string)groupBox.Tag);
                }
                if (parameters.Count == 0)
                {
                    break;
                }
                startPos++;
                for (int k = 0; k < parameters.Count; k++)
                {
                    if (k < 0) break;

                    lab1 = new Label();
                    lab1.Width = 55;
                    lab1.Height = 20;
                    lab1.Text = parameters[k].Value;
                    if (parameters[k].SavedName.StartsWith("Hole Depth") == true)
                    {
                        lab1.Location = new Point(5, startPos * 20);
                        groupBox.Controls.Add(lab1);
                    }
                    else if (parameters[k].SavedName.StartsWith("Hole Diameter") == true)
                    {
                        lab1.Location = new Point(5 + 55, startPos * 20);
                        groupBox.Controls.Add(lab1);
                    }
                    else if (parameters[k].SavedName.StartsWith("Hole MudWeight") == true)
                    {
                        lab1.Location = new Point(5 + 110, startPos * 20);
                        groupBox.Controls.Add(lab1);
                    }
                }
            }


            //for (int i = parameters.Count - 1; i >= 0; i -= 3)
            //{
            //    startPos++;
            //    for (int k = i; k > i - 3; k--)
            //    {
            //        if (k < 0) break;

            //        lab1 = new Label();
            //        lab1.Width = 55;
            //        lab1.Height = 20;
            //        lab1.Text = parameters[k].Value;
            //        if (parameters[k].SavedName.StartsWith("Hole Depth") == true)
            //        {
            //            lab1.Location = new Point(5, startPos * 20);
            //        }
            //        else if (parameters[k].SavedName.StartsWith("Hole Diameter") == true)
            //        {
            //            lab1.Location = new Point(5 + 55, startPos * 20);
            //        }
            //        else if (parameters[k].SavedName.StartsWith("Hole MudWeight") == true)
            //        {
            //            lab1.Location = new Point(5 + 110, startPos * 20);
            //        }

            //        groupBox.Controls.Add(lab1);
            //    }
            //    //lab1 = new Label();
            //    //lab1.Text = parameters[i - 2].Value;
            //    //lab1.Width = 55;
            //    //lab1.Height = 20;
            //    //lab1.Location = new Point(5, (++startPos) * 20);
            //    //groupBox.Controls.Add(lab1);

            //    //lab1 = new Label();
            //    //lab1.Text = parameters[i - 1].Value;
            //    //lab1.Width = 55;
            //    //lab1.Height = 20;
            //    //lab1.Location = new Point(5 + 55, (startPos) * 20);
            //    //groupBox.Controls.Add(lab1);

            //    //lab1 = new Label();
            //    //lab1.Text = parameters[i].Value;
            //    //lab1.Width = 55;
            //    //lab1.Height = 20;
            //    //lab1.Location = new Point(5 + 110, (startPos) * 20);
            //    //groupBox.Controls.Add(lab1);
            //}
        }

        Dictionary<string, Bitmap> GraphsCache = new Dictionary<string, Bitmap>();
        private void CheckBoxGraph_MouseEnter(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control == null)
                return;

            control.ForeColor = Color.Blue;
            control.Font = new Font(control.Font.FontFamily, 8.25f, FontStyle.Bold);

            string graphTitle = control.Text;
            string description = (string)control.Parent.Parent.Tag;
            string graphKey = description + graphTitle;

            Bitmap bitmap = null;
            if (GraphsCache.ContainsKey(graphKey) == true)
                bitmap = GraphsCache[graphKey];
            else
            {
                bitmap = MainWnd.ReadGraphFromInSite(description, graphTitle);
                if (bitmap != null)
                    GraphsCache.Add(graphKey, bitmap);
            }

            pbGraphPreview.BackgroundImage = bitmap;
        }

        private void CheckBoxGraph_MouseLeave(object sender, EventArgs e)
        {
            Control control = sender as Control;
            if (control == null)
                return;

            control.BackColor = Color.FromName("Transparent");
            control.ForeColor = Color.FromName("ControlText");
            control.Font = new Font(control.Font.FontFamily, 8.25f, FontStyle.Regular);
        }

        private void SetPrintInfo()
        {
            if (tbComment.Text != MainWnd.comment)
            {
                MainWnd.comment = tbComment.Text;

                MainWnd.SaveComment();
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            SetPrintInfo();

            string strLocks = string.Empty;
            if (CheckForLocks(out strLocks))
            {
                MainWnd.printMaxBHAReport(this, true);
            }
            else
                MessageBox.Show(strLocks);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            SetPrintInfo();

            string strLocks = string.Empty;
            if (CheckForLocks(out strLocks))
            {
                Cursor.Current = Cursors.WaitCursor;
                MainWnd.printMaxBHAReport(this, false);
            }
            else
                MessageBox.Show(strLocks);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (tbComment.Text != MainWnd.comment)
            {
                MainWnd.comment = tbComment.Text;

                MainWnd.SaveComment();
            }

            this.Close();
        }

        private void help_Click(object sender, EventArgs e)
        {
            string strHelpFile = Sperry.Utilities.SperryUtils.GetInsitePath() + "\\Bin\\Sag_Correction_(MaxBHA).chm";
            Help.ShowHelp(this, strHelpFile, HelpNavigator.Topic, "Print_(Dialog).htm");
        }

        private bool CheckForLocks(out string strLock)
        {
            string sWell = MainWnd.m_sWell;
            string sRun = MainWnd.m_adiDB.ConvertToRunAlias(MainWnd.m_Run);
            string sDescription = MainWnd.m_sDescription;
            StringBuilder sbLock = new StringBuilder();
            bool bCanContinue = true;

            sbLock.Append("Please close any application using the following dataset before continuing. \n");
            sbLock.Append("The following dataset(s) are locked :\n\n");

            List<AdiBasePrimaryKey> array = new List<AdiBasePrimaryKey>();
            array.Add(new AdiBasePrimaryKey(sWell, sRun, "MaxBHA Geometry", sDescription));
            array.Add(new AdiBasePrimaryKey(sWell, sRun, "MaxBHA results", sDescription));
            array.Add(new AdiBasePrimaryKey(sWell, sRun, "MaxBHA Survey", sDescription));
            array.Add(new AdiBasePrimaryKey(sWell, sRun, "MaxBHA Survey 2", sDescription));

            foreach (AdiBasePrimaryKey key in array)
            {
                try
                {
                    List<AdiBasePrimaryKey> matches = MainWnd.m_adiDB.QueryPKMatches(key);
                    if (matches != null)
                    {
                        if (matches.Count < 1)
                        {
                            continue;
                        }
                    }

                    AdiDataSet ds = new AdiDataSet(MainWnd.m_adiDB, key, AdiRecord.OpenMode.ReadWrite);
                    if (ds.Open() == false)
                    {
                        sbLock.Append("\t");
                        sbLock.Append(key.Well + " " + key.Run + " " + key.RecordName + " " + key.Description);
                        sbLock.Append("\n");
                        bCanContinue = false;
                    }
                    ds.Dispose();
                }
                catch
                {

                }
            }

            strLock = sbLock.ToString();
            return bCanContinue;
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox == null)
                return;

            TabPage tabPage = null;
            if (checkBox.Parent is TabPage)
                tabPage = checkBox.Parent as TabPage;
            else if (checkBox.Parent.Parent is TabPage)
                tabPage = checkBox.Parent.Parent as TabPage;
            else if (checkBox.Parent.Parent.Parent is TabPage)
                tabPage = checkBox.Parent.Parent.Parent as TabPage;

            if (tabPage == null)
                return;
            string key = tabPage.Text + checkBox.Text;
            if (checkBox.Checked == false && MainWnd.PrintCheckBoxStatusList.Contains(key) == false)
                MainWnd.PrintCheckBoxStatusList.Add(key);
            else if (checkBox.Checked == true && MainWnd.PrintCheckBoxStatusList.Contains(key) == true)
                MainWnd.PrintCheckBoxStatusList.Remove(key);
        }

        private void btnExportSurCorrection_Click(object sender, EventArgs e)
        {
            MainWnd.ExportResultData("Survey Correction");
        }

        private void bntExport_Click(object sender, EventArgs e)
        {
            List<string> calcOptionList = new List<string>();

            calcOptionList.Add("Survey Correction");

            if (calcOptionList.Count > 0)
            {
                MainWnd.ExportResultData(calcOptionList);
            }
        }

        private void frmPrint_Load(object sender, EventArgs e)
        {
            List<Parameter> parameters = new List<Parameter>();
            parameters.Add(new Parameter("Inclination(" + MainWnd.GetUnitName("Hole angle") + "):",
                "Inclination", AdiVariable.VariableType.VT_DOUBLE));
            parameters.Add(new Parameter("DLS(" + MainWnd.GetUnitName("Dogleg severity") + "):",
                "DogLeg Severity", AdiVariable.VariableType.VT_DOUBLE));
            parameters.Add(new Parameter("Mud Wt.(" + MainWnd.GetUnitName("Mud density") + "):",
                "Mud Weight", AdiVariable.VariableType.VT_DOUBLE));
            parameters.Add(new Parameter("Form.Index:", "Formation Index", AdiVariable.VariableType.VT_DOUBLE));

            DisplayDescriptionParameters("MaxBHA Geometry", parameters, grbSurveyHoleGeo);
            DisplayHoleSizeParameters(parameters.Count, grbSurveyHoleGeo);

            parameters.Clear();
            parameters.Add(new Parameter("Tool Type Desc:", "Tool Type Desc"));
            DisplayDescriptionParameters("MaxBHA Geometry", parameters, grbSurveyToolInfo, true);

            parameters.Clear();
            parameters.Add(new Parameter("Survey Desc In:", "Survey Desc"));
            parameters.Add(new Parameter("Survey Desc Out:", "Survey Desc Out"));
            parameters.Add(new Parameter("Start Depth(" + MainWnd.GetUnitName("Depth") + "):",
                "Start Depth", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            parameters.Add(new Parameter("End Depth(" + MainWnd.GetUnitName("Depth") + "):",
                "End Depth", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            parameters.Add(new Parameter("Svy to Bit(" + MainWnd.GetUnitName("Depth") + "):",
                "Svy to Bit", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            DisplayDescriptionParameters("MaxBHA Survey", parameters, grbSurveyParameters);

            pbGraphPreview.BackgroundImage = null;
        }

        private void btnExportSurveyCorrection_Click(object sender, EventArgs e)
        {
            MainWnd.ExportResultData("Survey Correction");
        }
    }

    public class Parameter
    {
        public Parameter(string displayName, string savedName, string value)
        {
            DisplayName = displayName;
            SavedName = savedName;
            Value = value;
        }

        public Parameter(string displayName, string savedName)
            : this(displayName, savedName, AdiVariable.VariableType.VT_STRING)
        {
            DisplayName = displayName;
            SavedName = savedName;
        }

        public Parameter(string displayName, string savedName, AdiVariable.VariableType variableType)
        {
            DisplayName = displayName;
            SavedName = savedName;
            VariableType = variableType;
        }

        public Parameter(string displayName, string savedName, AdiVariable.VariableType variableType, string shortUnit)
            : this(displayName, savedName, variableType)
        {
            ShortUnit = shortUnit;
        }

        public Parameter(string savedName)
            : this(savedName, savedName, AdiVariable.VariableType.VT_STRING)
        {
        }

        public Parameter(string savedName, AdiVariable.VariableType variableType)
            : this(savedName, savedName, variableType)
        {
        }

        public AdiVariable.VariableType VariableType;
        public string SavedName = string.Empty;
        public string DisplayName = string.Empty;
        public string Value = string.Empty;
        public string ShortUnit = null;
    }

    public partial class HorizontalDivider : UserControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // HorizontalDivider
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Name = "HorizontalDivider";
            this.Size = new System.Drawing.Size(150, 15);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.HorizontalDivider_Paint);
            this.ResumeLayout(false);

        }

        #endregion

        public HorizontalDivider()
        {
            InitializeComponent();
        }

        private void HorizontalDivider_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = this.ClientRectangle;
            Pen darkPen = new Pen(SystemColors.ControlDark, 1);
            Pen LightPen = new Pen(Color.White);
            g.DrawLine(darkPen, r.Left, r.Top, r.Right, r.Top);
            g.DrawLine(LightPen, r.Left, r.Top + 1, r.Right, r.Top + 1);
        }


        private void LineV_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = this.ClientRectangle;
            Pen darkPen = new Pen(SystemColors.ControlDark, 1);
            Pen lightPen = new Pen(Color.White);
            g.DrawLine(darkPen, r.Left, r.Top, r.Left, r.Bottom);
            g.DrawLine(lightPen, r.Left + 1, r.Top, r.Left + 1, r.Bottom);

        }
    }
}

