using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using System.Threading;

namespace Sag_Correction_MaxBHA
{
    public partial class SagCorrection
    {
        

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SagCorrection));
            this.ilToolBar = new System.Windows.Forms.ImageList(this.components);
            this.stbMain = new System.Windows.Forms.StatusBar();
            this.stpProgress = new System.Windows.Forms.StatusBarPanel();
            this.stpOrigModel = new System.Windows.Forms.StatusBarPanel();
            this.stpCalcStatus = new System.Windows.Forms.StatusBarPanel();
            this.stpServer = new System.Windows.Forms.StatusBarPanel();
            this.stpUnit = new System.Windows.Forms.StatusBarPanel();
            this.openFileDlg = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDlg = new System.Windows.Forms.SaveFileDialog();
            this.dlgPrint = new System.Windows.Forms.PrintDialog();
            this.printDocument = new System.Drawing.Printing.PrintDocument();
            this.dlgPreview = new System.Windows.Forms.PrintPreviewDialog();
            this.pbProgress = new System.Windows.Forms.ProgressBar();
            this.plSchematic = new System.Windows.Forms.Panel();
            this.gbSchematic = new System.Windows.Forms.GroupBox();
            this.pictureCircle = new System.Windows.Forms.PictureBox();
            this.bhaConfig = new FlexGraphControl.SchematicControl();
            this.label1 = new System.Windows.Forms.Label();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.plChart = new System.Windows.Forms.Panel();
            this.fgResultChart = new FlexGraphControl.FlexGraph();
            this.tabResultChart = new System.Windows.Forms.TabControl();
            this.fgResultChartMemo = new FlexGraphControl.FlexGraph();
            this.plConfig = new System.Windows.Forms.Panel();
            this.cbDDEMode = new System.Windows.Forms.ComboBox();
            this.chkUseDDE = new System.Windows.Forms.CheckBox();
            this.gbTimeLimit = new System.Windows.Forms.GroupBox();
            this.ckTimeLimit = new System.Windows.Forms.CheckBox();
            this.label14 = new System.Windows.Forms.Label();
            this.tbTimeLimit = new System.Windows.Forms.TextBox();
            this.gbRealtime = new System.Windows.Forms.GroupBox();
            this.chkReprocessAll = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbxNum = new System.Windows.Forms.TextBox();
            this.gbOption = new System.Windows.Forms.GroupBox();
            this.rbtnAdvance = new System.Windows.Forms.RadioButton();
            this.rbtnStandard = new System.Windows.Forms.RadioButton();
            this.gbGeneral = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbWell = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbRun = new System.Windows.Forms.ComboBox();
            this.cbDesc = new System.Windows.Forms.ComboBox();
            this.gbGeometry = new System.Windows.Forms.GroupBox();
            this.cbBorehole = new System.Windows.Forms.ComboBox();
            this.comboBoxHoleSize = new System.Windows.Forms.ComboBox();
            this.fgHole = new C1.Win.C1FlexGrid.C1FlexGrid();
            this.cbHoleSize = new System.Windows.Forms.CheckBox();
            this.rbMultiHole = new System.Windows.Forms.RadioButton();
            this.rbSingleHole = new System.Windows.Forms.RadioButton();
            this.tbSingleHz = new System.Windows.Forms.TextBox();
            this.tbMud = new System.Windows.Forms.TextBox();
            this.lbMudWeight = new System.Windows.Forms.Label();
            this.lblSingleHoleSize = new System.Windows.Forms.Label();
            this.gbDrillstringType = new System.Windows.Forms.GroupBox();
            this.plRegulus = new System.Windows.Forms.Panel();
            this.label24 = new System.Windows.Forms.Label();
            this._tbPadPos = new System.Windows.Forms.TextBox();
            this._tbRssForce = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this._tbWobLoss = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this._tbHoleOvg = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.plGeo = new System.Windows.Forms.Panel();
            this.ckEDL = new System.Windows.Forms.CheckBox();
            this.plV = new System.Windows.Forms.Panel();
            this.lbMPF = new System.Windows.Forms.Label();
            this.tbMPF = new System.Windows.Forms.TextBox();
            this.lbMPE = new System.Windows.Forms.Label();
            this.tbMPE = new System.Windows.Forms.TextBox();
            this.lbAPE = new System.Windows.Forms.Label();
            this.tbAPE = new System.Windows.Forms.TextBox();
            this.plRotary = new System.Windows.Forms.Panel();
            this.plMotor = new System.Windows.Forms.Panel();
            this.plEZ = new System.Windows.Forms.Panel();
            this.gbSurvey = new System.Windows.Forms.GroupBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.tbSvyToolfaceRec = new System.Windows.Forms.ComboBox();
            this.cbSvyDeflec = new System.Windows.Forms.ComboBox();
            this.cbSvyToolface = new System.Windows.Forms.ComboBox();
            this.tbSvyDeflecRec = new System.Windows.Forms.ComboBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cbSvyTFDesc2 = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lbWarning2 = new System.Windows.Forms.Label();
            this.tbSvyStart2 = new System.Windows.Forms.TextBox();
            this.cbSvyOutput2 = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbSvyBit2 = new System.Windows.Forms.TextBox();
            this.tbSvyEnd2 = new System.Windows.Forms.TextBox();
            this.cbSvyInput2 = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lblStoB2 = new System.Windows.Forms.Label();
            this.cbSvySensor2 = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbSvyTFDesc1 = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lbWarning1 = new System.Windows.Forms.Label();
            this.tbSvyStart = new System.Windows.Forms.TextBox();
            this.cbSvyInput1 = new System.Windows.Forms.ComboBox();
            this.lblEndDepth = new System.Windows.Forms.Label();
            this.lblInput = new System.Windows.Forms.Label();
            this.lblOutput = new System.Windows.Forms.Label();
            this.lblStoB = new System.Windows.Forms.Label();
            this.tbSvyEnd = new System.Windows.Forms.TextBox();
            this.lblSartDepth = new System.Windows.Forms.Label();
            this.tbSvyBit1 = new System.Windows.Forms.TextBox();
            this.cbSvyOutput1 = new System.Windows.Forms.ComboBox();
            this.lblSensor = new System.Windows.Forms.Label();
            this.cbSvySensor1 = new System.Windows.Forms.ComboBox();
            this.rbDualSurvey = new System.Windows.Forms.RadioButton();
            this.rbSingleSurvey = new System.Windows.Forms.RadioButton();
            this.geoControl = new GeometryControl.ComponentControl();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.error1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.lbStatus1 = new System.Windows.Forms.Label();
            this.lbStatus2 = new System.Windows.Forms.Label();
            this.tabSurveys = new System.Windows.Forms.TabControl();
            this.tabSurvey1 = new System.Windows.Forms.TabPage();
            this.fgSurvey1 = new C1.Win.C1FlexGrid.C1FlexGrid();
            this.tabSurvey2 = new System.Windows.Forms.TabPage();
            this.fgSurvey2 = new C1.Win.C1FlexGrid.C1FlexGrid();
            this.panelLeftTop = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnExtend = new System.Windows.Forms.Button();
            this.imagebutton = new System.Windows.Forms.ImageList(this.components);
            this.label15 = new System.Windows.Forms.Label();
            this.splitter2 = new System.Windows.Forms.Splitter();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbZoomIn = new System.Windows.Forms.ToolStripButton();
            this.tsbZoomAll = new System.Windows.Forms.ToolStripButton();
            this.tsbPan = new System.Windows.Forms.ToolStripButton();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSave = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoad = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.menuRun = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRealtimeRun = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuReport = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuServer = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSetRTParameters = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoadDefaultDrillstring = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRefreshWell = new System.Windows.Forms.ToolStripMenuItem();
            this.menuView = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToolBar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStatusBar = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.menuConfigPanel = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripSeparator();
            this.menuZoomIn = new System.Windows.Forms.ToolStripMenuItem();
            this.menuZoomAll = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPan = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripSeparator();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tsbRun = new System.Windows.Forms.ToolStripButton();
            this.tsbRealtime = new System.Windows.Forms.ToolStripButton();
            this.tsbReport = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbZoominMain = new System.Windows.Forms.ToolStripButton();
            this.tsbZoomAllMain = new System.Windows.Forms.ToolStripButton();
            this.tsbPanMain = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbServer = new System.Windows.Forms.ToolStripButton();
            this.tsbSetRTParameter = new System.Windows.Forms.ToolStripButton();
            this.tsbLoadDefaultDrillstring = new System.Windows.Forms.ToolStripButton();
            this.tsbRefreshWell = new System.Windows.Forms.ToolStripButton();
            this.tsbSurveyParameters = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbHelp = new System.Windows.Forms.ToolStripButton();
            this.label10 = new System.Windows.Forms.Label();
            this.lblLicense = new Sag_Correction_MaxBHA.BlinkingLabel();
            ((System.ComponentModel.ISupportInitialize)(this.stpProgress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stpProgress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stpOrigModel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stpCalcStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stpServer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stpUnit)).BeginInit();
            this.plSchematic.SuspendLayout();
            this.gbSchematic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureCircle)).BeginInit();
            this.plChart.SuspendLayout();
            this.plConfig.SuspendLayout();
            this.gbTimeLimit.SuspendLayout();
            this.gbRealtime.SuspendLayout();
            this.gbOption.SuspendLayout();
            this.gbGeneral.SuspendLayout();
            this.gbGeometry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgHole)).BeginInit();
            this.gbDrillstringType.SuspendLayout();
            this.plRegulus.SuspendLayout();
            this.plGeo.SuspendLayout();
            this.plV.SuspendLayout();
            this.gbSurvey.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.error1)).BeginInit();
            this.tabSurveys.SuspendLayout();
            this.tabSurvey1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgSurvey1)).BeginInit();
            this.tabSurvey2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgSurvey2)).BeginInit();
            this.panelLeftTop.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // ilToolBar
            // 
            this.ilToolBar.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.ilToolBar.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ilToolBar.ImageStream")));
            this.ilToolBar.TransparentColor = System.Drawing.Color.Transparent;
            this.ilToolBar.Images.SetKeyName(0, "");
            this.ilToolBar.Images.SetKeyName(1, "");
            this.ilToolBar.Images.SetKeyName(2, "");
            this.ilToolBar.Images.SetKeyName(3, "");
            this.ilToolBar.Images.SetKeyName(4, "");
            this.ilToolBar.Images.SetKeyName(5, "");
            this.ilToolBar.Images.SetKeyName(6, "");
            this.ilToolBar.Images.SetKeyName(7, "");
            this.ilToolBar.Images.SetKeyName(8, "");
            this.ilToolBar.Images.SetKeyName(9, "");
            this.ilToolBar.Images.SetKeyName(10, "");
            this.ilToolBar.Images.SetKeyName(11, "");
            this.ilToolBar.Images.SetKeyName(12, "");
            this.ilToolBar.Images.SetKeyName(13, "");
            this.ilToolBar.Images.SetKeyName(14, "");
            this.ilToolBar.Images.SetKeyName(15, "");
            this.ilToolBar.Images.SetKeyName(16, "");
            this.ilToolBar.Images.SetKeyName(17, "");
            this.ilToolBar.Images.SetKeyName(18, "");
            this.ilToolBar.Images.SetKeyName(19, "");
            this.ilToolBar.Images.SetKeyName(20, "");
            this.ilToolBar.Images.SetKeyName(21, "");
            this.ilToolBar.Images.SetKeyName(22, "");
            this.ilToolBar.Images.SetKeyName(23, "computer_link.png");
            this.ilToolBar.Images.SetKeyName(24, "information.png");
            // 
            // stbMain
            // 
            this.stbMain.Location = new System.Drawing.Point(0, 709);
            this.stbMain.Name = "stbMain";
            this.stbMain.Panels.AddRange(new System.Windows.Forms.StatusBarPanel[] {
            this.stpProgress,
            this.stpOrigModel,
            this.stpCalcStatus,
            this.stpServer,
            this.stpUnit});
            this.stbMain.ShowPanels = true;
            this.stbMain.Size = new System.Drawing.Size(1016, 25);
            this.stbMain.TabIndex = 1;
            // 
            // stpProgress
            // 
            this.stpProgress.Name = "stpProgress";
            this.stpProgress.ToolTipText = "Progress";
            this.stpProgress.Width = 280;
            // 
            // stpOrigModel
            // 
            this.stpOrigModel.Name = "stpOrigModel";
            this.stpOrigModel.ToolTipText = "BHA Model";
            this.stpOrigModel.Width = 280;
            // 
            // stpCalcStatus
            // 
            this.stpCalcStatus.Name = "stpCalcStatus";
            this.stpCalcStatus.ToolTipText = "Calc Status";
            this.stpCalcStatus.Width = 240;
            // 
            // stpServer
            // 
            this.stpServer.Alignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.stpServer.Name = "stpServer";
            this.stpServer.Text = "-LOCAL-";
            this.stpServer.ToolTipText = "INSITE Server";
            // 
            // stpUnit
            // 
            this.stpUnit.Alignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.stpUnit.Name = "stpUnit";
            this.stpUnit.Text = "English";
            this.stpUnit.ToolTipText = "UnitSet";
            this.stpUnit.Width = 70;
            // 
            // openFileDlg
            // 
            this.openFileDlg.Filter = "BHA File(*.bha)|*.bha";
            // 
            // saveFileDlg
            // 
            this.saveFileDlg.Filter = "BHA File(*.bha)|*.bha";
            // 
            // dlgPreview
            // 
            this.dlgPreview.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.dlgPreview.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.dlgPreview.ClientSize = new System.Drawing.Size(400, 300);
            this.dlgPreview.Enabled = true;
            this.dlgPreview.Icon = ((System.Drawing.Icon)(resources.GetObject("dlgPreview.Icon")));
            this.dlgPreview.Name = "dlgPreview";
            this.dlgPreview.Visible = false;
            // 
            // pbProgress
            // 
            this.pbProgress.Location = new System.Drawing.Point(1, 736);
            this.pbProgress.Name = "pbProgress";
            this.pbProgress.Size = new System.Drawing.Size(333, 21);
            this.pbProgress.Step = 5;
            this.pbProgress.TabIndex = 6;
            // 
            // plSchematic
            // 
            this.plSchematic.Controls.Add(this.gbSchematic);
            this.plSchematic.Dock = System.Windows.Forms.DockStyle.Right;
            this.plSchematic.Location = new System.Drawing.Point(719, 55);
            this.plSchematic.Name = "plSchematic";
            this.plSchematic.Size = new System.Drawing.Size(297, 654);
            this.plSchematic.TabIndex = 16;
            // 
            // gbSchematic
            // 
            this.gbSchematic.Controls.Add(this.pictureCircle);
            this.gbSchematic.Controls.Add(this.bhaConfig);
            this.gbSchematic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbSchematic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSchematic.Location = new System.Drawing.Point(0, 0);
            this.gbSchematic.Name = "gbSchematic";
            this.gbSchematic.Size = new System.Drawing.Size(297, 654);
            this.gbSchematic.TabIndex = 0;
            this.gbSchematic.TabStop = false;
            this.gbSchematic.Text = "Schematic";
            // 
            // pictureCircle
            // 
            this.pictureCircle.BackColor = System.Drawing.Color.Cornsilk;
            this.pictureCircle.Image = global::Sag_Correction_MaxBHA.Properties.Resources.progress;
            this.pictureCircle.InitialImage = null;
            this.pictureCircle.Location = new System.Drawing.Point(136, 348);
            this.pictureCircle.Name = "pictureCircle";
            this.pictureCircle.Size = new System.Drawing.Size(38, 37);
            this.pictureCircle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureCircle.TabIndex = 5;
            this.pictureCircle.TabStop = false;
            this.pictureCircle.Visible = false;
            // 
            // bhaConfig
            // 
            this.bhaConfig.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bhaConfig.BackgroundImage")));
            this.bhaConfig.BitAngleUnit = "";
            this.bhaConfig.ContactUnit = "";
            this.bhaConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bhaConfig.DogLegUnit = "";
            this.bhaConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bhaConfig.Interactive = true;
            this.bhaConfig.Location = new System.Drawing.Point(3, 19);
            this.bhaConfig.MinimumLengthToDisplay = 0D;
            this.bhaConfig.Name = "bhaConfig";
            this.bhaConfig.ShowBHAColor = true;
            this.bhaConfig.Size = new System.Drawing.Size(291, 632);
            this.bhaConfig.TabIndex = 0;
            this.bhaConfig.TabStop = false;
            this.bhaConfig.Resize += new System.EventHandler(this.bhaConfig_Resize);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(19, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 16);
            this.label1.TabIndex = 18;
            this.label1.Text = "Toolface: ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitter1
            // 
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Right;
            this.splitter1.Location = new System.Drawing.Point(715, 55);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(4, 654);
            this.splitter1.TabIndex = 0;
            this.splitter1.TabStop = false;
            // 
            // plChart
            // 
            this.plChart.AutoScroll = true;
            this.plChart.Controls.Add(this.fgResultChart);
            this.plChart.Controls.Add(this.tabResultChart);
            this.plChart.Controls.Add(this.fgResultChartMemo);
            this.plChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plChart.Location = new System.Drawing.Point(0, 0);
            this.plChart.Name = "plChart";
            this.plChart.Size = new System.Drawing.Size(715, 246);
            this.plChart.TabIndex = 18;
            // 
            // fgResultChart
            // 
            this.fgResultChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fgResultChart.AxisColor = System.Drawing.Color.Black;
            this.fgResultChart.BackColor = System.Drawing.Color.White;
            this.fgResultChart.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.fgResultChart.BottomSpace = 30;
            this.fgResultChart.GridColor = System.Drawing.Color.Silver;
            this.fgResultChart.GridStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.fgResultChart.GridVisible = true;
            this.fgResultChart.Highlight = false;
            this.fgResultChart.HLabel = null;
            this.fgResultChart.HorStickerFormat = "0.00";
            this.fgResultChart.IsXMinorGridVisible = true;
            this.fgResultChart.IsYMinorGridVisible = true;
            this.fgResultChart.LeftSpace = 75;
            this.fgResultChart.Location = new System.Drawing.Point(6, 28);
            this.fgResultChart.MinorGridColor = System.Drawing.Color.LightGray;
            this.fgResultChart.MinorGridStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.fgResultChart.Mode = FlexGraphControl.ZOOMMODE.NONE;
            this.fgResultChart.Name = "fgResultChart";
            this.fgResultChart.PanelColor = System.Drawing.SystemColors.Control;
            this.fgResultChart.Reverse = false;
            this.fgResultChart.RightSpace = 20;
            this.fgResultChart.Size = new System.Drawing.Size(701, 210);
            this.fgResultChart.SquareLog = false;
            this.fgResultChart.TabIndex = 1;
            this.fgResultChart.Type = FlexGraphControl.GRAPHTYPE.TYPE_XY;
            this.fgResultChart.UpperSpace = 5;
            this.fgResultChart.VerStickerFormat = "0.00";
            this.fgResultChart.VLabel = null;
            this.fgResultChart.XAxisScale = FlexGraphControl.AxisScale.Linear;
            this.fgResultChart.XAxisTick = 10;
            this.fgResultChart.XAxisVisible = true;
            this.fgResultChart.XMax = 100D;
            this.fgResultChart.XMin = 1D;
            this.fgResultChart.YAxisScale = FlexGraphControl.AxisScale.Linear;
            this.fgResultChart.YAxisTick = 5;
            this.fgResultChart.YAxisVisible = true;
            this.fgResultChart.YMax = 100D;
            this.fgResultChart.YMin = 1D;
            this.fgResultChart.DoubleClick += new System.EventHandler(this.fgResultChart_DoubleClick);
            // 
            // tabResultChart
            // 
            this.tabResultChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabResultChart.Location = new System.Drawing.Point(0, 0);
            this.tabResultChart.Name = "tabResultChart";
            this.tabResultChart.SelectedIndex = 0;
            this.tabResultChart.Size = new System.Drawing.Size(715, 246);
            this.tabResultChart.TabIndex = 2;
            this.tabResultChart.SelectedIndexChanged += new System.EventHandler(this.tabResultChart_SelectedIndexChanged);
            // 
            // fgResultChartMemo
            // 
            this.fgResultChartMemo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fgResultChartMemo.AxisColor = System.Drawing.Color.Black;
            this.fgResultChartMemo.BackColor = System.Drawing.Color.White;
            this.fgResultChartMemo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.fgResultChartMemo.BottomSpace = 30;
            this.fgResultChartMemo.GridColor = System.Drawing.Color.Silver;
            this.fgResultChartMemo.GridStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.fgResultChartMemo.GridVisible = true;
            this.fgResultChartMemo.Highlight = false;
            this.fgResultChartMemo.HLabel = null;
            this.fgResultChartMemo.HorStickerFormat = "0.00";
            this.fgResultChartMemo.IsXMinorGridVisible = true;
            this.fgResultChartMemo.IsYMinorGridVisible = true;
            this.fgResultChartMemo.LeftSpace = 75;
            this.fgResultChartMemo.Location = new System.Drawing.Point(6, 28);
            this.fgResultChartMemo.MinorGridColor = System.Drawing.Color.LightGray;
            this.fgResultChartMemo.MinorGridStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            this.fgResultChartMemo.Mode = FlexGraphControl.ZOOMMODE.NONE;
            this.fgResultChartMemo.Name = "fgResultChartMemo";
            this.fgResultChartMemo.PanelColor = System.Drawing.SystemColors.Control;
            this.fgResultChartMemo.Reverse = false;
            this.fgResultChartMemo.RightSpace = 20;
            this.fgResultChartMemo.Size = new System.Drawing.Size(701, 210);
            this.fgResultChartMemo.SquareLog = false;
            this.fgResultChartMemo.TabIndex = 2;
            this.fgResultChartMemo.Type = FlexGraphControl.GRAPHTYPE.TYPE_XY;
            this.fgResultChartMemo.UpperSpace = 5;
            this.fgResultChartMemo.VerStickerFormat = "0.00";
            this.fgResultChartMemo.VLabel = null;
            this.fgResultChartMemo.XAxisScale = FlexGraphControl.AxisScale.Linear;
            this.fgResultChartMemo.XAxisTick = 10;
            this.fgResultChartMemo.XAxisVisible = true;
            this.fgResultChartMemo.XMax = 100D;
            this.fgResultChartMemo.XMin = 1D;
            this.fgResultChartMemo.YAxisScale = FlexGraphControl.AxisScale.Linear;
            this.fgResultChartMemo.YAxisTick = 5;
            this.fgResultChartMemo.YAxisVisible = true;
            this.fgResultChartMemo.YMax = 100D;
            this.fgResultChartMemo.YMin = 1D;
            // 
            // plConfig
            // 
            this.plConfig.AutoScroll = true;
            this.plConfig.BackColor = System.Drawing.SystemColors.Control;
            this.plConfig.Controls.Add(this.cbDDEMode);
            this.plConfig.Controls.Add(this.chkUseDDE);
            this.plConfig.Controls.Add(this.gbTimeLimit);
            this.plConfig.Controls.Add(this.gbRealtime);
            this.plConfig.Controls.Add(this.gbOption);
            this.plConfig.Controls.Add(this.gbGeneral);
            this.plConfig.Controls.Add(this.gbGeometry);
            this.plConfig.Controls.Add(this.gbDrillstringType);
            this.plConfig.Controls.Add(this.gbSurvey);
            this.plConfig.Dock = System.Windows.Forms.DockStyle.Top;
            this.plConfig.Location = new System.Drawing.Point(0, 0);
            this.plConfig.Name = "plConfig";
            this.plConfig.Size = new System.Drawing.Size(715, 399);
            this.plConfig.TabIndex = 2;
            // 
            // cbDDEMode
            // 
            this.cbDDEMode.FormattingEnabled = true;
            this.cbDDEMode.Items.AddRange(new object[] {
            "Partial non-linear v1.0",
            "Linear v2.1",
            "Linear v3"});
            this.cbDDEMode.Location = new System.Drawing.Point(860, 312);
            this.cbDDEMode.Name = "cbDDEMode";
            this.cbDDEMode.Size = new System.Drawing.Size(117, 24);
            this.cbDDEMode.TabIndex = 62;
            this.cbDDEMode.SelectedIndexChanged += new System.EventHandler(this.cbDDEMode_SelectedIndexChanged);
            // 
            // chkUseDDE
            // 
            this.chkUseDDE.AutoSize = true;
            this.chkUseDDE.Location = new System.Drawing.Point(756, 312);
            this.chkUseDDE.Name = "chkUseDDE";
            this.chkUseDDE.Size = new System.Drawing.Size(98, 21);
            this.chkUseDDE.TabIndex = 61;
            this.chkUseDDE.Text = "DDE Mode";
            this.chkUseDDE.UseVisualStyleBackColor = true;
            this.chkUseDDE.CheckedChanged += new System.EventHandler(this.chkUseDDE_CheckedChanged);
            // 
            // gbTimeLimit
            // 
            this.gbTimeLimit.Controls.Add(this.ckTimeLimit);
            this.gbTimeLimit.Controls.Add(this.label14);
            this.gbTimeLimit.Controls.Add(this.tbTimeLimit);
            this.gbTimeLimit.Location = new System.Drawing.Point(750, 342);
            this.gbTimeLimit.Name = "gbTimeLimit";
            this.gbTimeLimit.Size = new System.Drawing.Size(161, 51);
            this.gbTimeLimit.TabIndex = 60;
            this.gbTimeLimit.TabStop = false;
            // 
            // ckTimeLimit
            // 
            this.ckTimeLimit.AutoSize = true;
            this.ckTimeLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckTimeLimit.Location = new System.Drawing.Point(0, 0);
            this.ckTimeLimit.Name = "ckTimeLimit";
            this.ckTimeLimit.Size = new System.Drawing.Size(125, 21);
            this.ckTimeLimit.TabIndex = 57;
            this.ckTimeLimit.Text = "Calc Time Limit";
            this.ckTimeLimit.UseVisualStyleBackColor = true;
            this.ckTimeLimit.CheckedChanged += new System.EventHandler(this.ckTimeLimit_CheckedChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(116, 24);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(30, 17);
            this.label14.TabIndex = 65;
            this.label14.Text = "min";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbTimeLimit
            // 
            this.tbTimeLimit.Enabled = false;
            this.tbTimeLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTimeLimit.Location = new System.Drawing.Point(18, 21);
            this.tbTimeLimit.Name = "tbTimeLimit";
            this.tbTimeLimit.Size = new System.Drawing.Size(96, 23);
            this.tbTimeLimit.TabIndex = 31;
            this.tbTimeLimit.Text = "1";
            // 
            // gbRealtime
            // 
            this.gbRealtime.Controls.Add(this.chkReprocessAll);
            this.gbRealtime.Controls.Add(this.label6);
            this.gbRealtime.Controls.Add(this.tbxNum);
            this.gbRealtime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRealtime.Location = new System.Drawing.Point(8, 325);
            this.gbRealtime.Name = "gbRealtime";
            this.gbRealtime.Size = new System.Drawing.Size(224, 70);
            this.gbRealtime.TabIndex = 59;
            this.gbRealtime.TabStop = false;
            this.gbRealtime.Text = "Real-time";
            // 
            // chkReprocessAll
            // 
            this.chkReprocessAll.AutoSize = true;
            this.chkReprocessAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkReprocessAll.Location = new System.Drawing.Point(11, 22);
            this.chkReprocessAll.Name = "chkReprocessAll";
            this.chkReprocessAll.Size = new System.Drawing.Size(160, 21);
            this.chkReprocessAll.TabIndex = 66;
            this.chkReprocessAll.Text = "Reprocess All Points";
            this.chkReprocessAll.UseVisualStyleBackColor = true;
            this.chkReprocessAll.CheckedChanged += new System.EventHandler(this.chkReprocessAll_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(7, 45);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(184, 17);
            this.label6.TabIndex = 37;
            this.label6.Text = "Num of Points to Reprocess";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbxNum
            // 
            this.tbxNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxNum.Location = new System.Drawing.Point(181, 42);
            this.tbxNum.Name = "tbxNum";
            this.tbxNum.Size = new System.Drawing.Size(35, 23);
            this.tbxNum.TabIndex = 66;
            this.tbxNum.Text = "1";
            // 
            // gbOption
            // 
            this.gbOption.Controls.Add(this.rbtnAdvance);
            this.gbOption.Controls.Add(this.rbtnStandard);
            this.gbOption.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbOption.Location = new System.Drawing.Point(8, 2);
            this.gbOption.Name = "gbOption";
            this.gbOption.Size = new System.Drawing.Size(224, 51);
            this.gbOption.TabIndex = 1;
            this.gbOption.TabStop = false;
            this.gbOption.Text = "Calculation Option";
            // 
            // rbtnAdvance
            // 
            this.rbtnAdvance.AutoSize = true;
            this.rbtnAdvance.Enabled = false;
            this.rbtnAdvance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rbtnAdvance.Location = new System.Drawing.Point(118, 22);
            this.rbtnAdvance.Name = "rbtnAdvance";
            this.rbtnAdvance.Size = new System.Drawing.Size(92, 21);
            this.rbtnAdvance.TabIndex = 1;
            this.rbtnAdvance.TabStop = true;
            this.rbtnAdvance.Text = "Advanced";
            this.rbtnAdvance.UseVisualStyleBackColor = true;
            // 
            // rbtnStandard
            // 
            this.rbtnStandard.AutoSize = true;
            this.rbtnStandard.Checked = true;
            this.rbtnStandard.Enabled = false;
            this.rbtnStandard.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.rbtnStandard.Location = new System.Drawing.Point(20, 22);
            this.rbtnStandard.Name = "rbtnStandard";
            this.rbtnStandard.Size = new System.Drawing.Size(63, 21);
            this.rbtnStandard.TabIndex = 0;
            this.rbtnStandard.TabStop = true;
            this.rbtnStandard.Text = "Basic";
            this.rbtnStandard.UseVisualStyleBackColor = true;
            this.rbtnStandard.CheckedChanged += new System.EventHandler(this.rbtnStandard_CheckedChanged);
            // 
            // gbGeneral
            // 
            this.gbGeneral.Controls.Add(this.label4);
            this.gbGeneral.Controls.Add(this.label3);
            this.gbGeneral.Controls.Add(this.cbWell);
            this.gbGeneral.Controls.Add(this.label2);
            this.gbGeneral.Controls.Add(this.cbRun);
            this.gbGeneral.Controls.Add(this.cbDesc);
            this.gbGeneral.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.gbGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbGeneral.Location = new System.Drawing.Point(8, 54);
            this.gbGeneral.Name = "gbGeneral";
            this.gbGeneral.Size = new System.Drawing.Size(224, 124);
            this.gbGeneral.TabIndex = 2;
            this.gbGeneral.TabStop = false;
            this.gbGeneral.Text = "General";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(34, 59);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 17);
            this.label4.TabIndex = 56;
            this.label4.Text = "Run";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(7, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 17);
            this.label3.TabIndex = 55;
            this.label3.Text = "Drillstring";
            // 
            // cbWell
            // 
            this.cbWell.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbWell.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWell.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbWell.FormattingEnabled = true;
            this.cbWell.Location = new System.Drawing.Point(72, 24);
            this.cbWell.Name = "cbWell";
            this.cbWell.Size = new System.Drawing.Size(132, 24);
            this.cbWell.TabIndex = 0;
            this.cbWell.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cbWell_DrawItem);
            this.cbWell.SelectedIndexChanged += new System.EventHandler(this.cbWell_SelectedIndexChanged);
            this.cbWell.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.cbWell_MouseWheel);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(32, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 17);
            this.label2.TabIndex = 54;
            this.label2.Text = "Well";
            // 
            // cbRun
            // 
            this.cbRun.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbRun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRun.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbRun.FormattingEnabled = true;
            this.cbRun.Location = new System.Drawing.Point(72, 55);
            this.cbRun.Name = "cbRun";
            this.cbRun.Size = new System.Drawing.Size(132, 24);
            this.cbRun.TabIndex = 1;
            this.cbRun.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cbRun_DrawItem);
            this.cbRun.SelectedIndexChanged += new System.EventHandler(this.cbRun_SelectedIndexChanged);
            this.cbRun.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.cbRun_MouseWheel);
            // 
            // cbDesc
            // 
            this.cbDesc.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbDesc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDesc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbDesc.FormattingEnabled = true;
            this.cbDesc.Location = new System.Drawing.Point(72, 87);
            this.cbDesc.Name = "cbDesc";
            this.cbDesc.Size = new System.Drawing.Size(132, 24);
            this.cbDesc.TabIndex = 2;
            this.cbDesc.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cbDesc_DrawItem);
            this.cbDesc.SelectedIndexChanged += new System.EventHandler(this.cbDesc_SelectedIndexChanged);
            this.cbDesc.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.cbDesc_MouseWheel);
            // 
            // gbGeometry
            // 
            this.gbGeometry.BackColor = System.Drawing.SystemColors.Control;
            this.gbGeometry.Controls.Add(this.cbBorehole);
            this.gbGeometry.Controls.Add(this.comboBoxHoleSize);
            this.gbGeometry.Controls.Add(this.fgHole);
            this.gbGeometry.Controls.Add(this.cbHoleSize);
            this.gbGeometry.Controls.Add(this.rbMultiHole);
            this.gbGeometry.Controls.Add(this.rbSingleHole);
            this.gbGeometry.Controls.Add(this.tbSingleHz);
            this.gbGeometry.Controls.Add(this.tbMud);
            this.gbGeometry.Controls.Add(this.lbMudWeight);
            this.gbGeometry.Controls.Add(this.lblSingleHoleSize);
            this.gbGeometry.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbGeometry.Location = new System.Drawing.Point(750, 2);
            this.gbGeometry.Name = "gbGeometry";
            this.gbGeometry.Size = new System.Drawing.Size(274, 300);
            this.gbGeometry.TabIndex = 4;
            this.gbGeometry.TabStop = false;
            this.gbGeometry.Text = "Hole Geometry";
            // 
            // cbBorehole
            // 
            this.cbBorehole.FormattingEnabled = true;
            this.cbBorehole.Location = new System.Drawing.Point(152, 20);
            this.cbBorehole.Name = "cbBorehole";
            this.cbBorehole.Size = new System.Drawing.Size(116, 25);
            this.cbBorehole.TabIndex = 31;
            // 
            // comboBoxHoleSize
            // 
            this.comboBoxHoleSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxHoleSize.Enabled = false;
            this.comboBoxHoleSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxHoleSize.FormattingEnabled = true;
            this.comboBoxHoleSize.Location = new System.Drawing.Point(16, 231);
            this.comboBoxHoleSize.Name = "comboBoxHoleSize";
            this.comboBoxHoleSize.Size = new System.Drawing.Size(127, 25);
            this.comboBoxHoleSize.TabIndex = 5;
            this.comboBoxHoleSize.SelectedIndexChanged += new System.EventHandler(this.comboBoxHoleSize_SelectedIndexChanged);
            this.comboBoxHoleSize.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.comboBoxHoleSize_MouseWheel);
            // 
            // fgHole
            // 
            this.fgHole.AllowDelete = true;
            this.fgHole.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.None;
            this.fgHole.BackColor = System.Drawing.SystemColors.Control;
            this.fgHole.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.Light3D;
            this.fgHole.ColumnInfo = resources.GetString("fgHole.ColumnInfo");
            this.fgHole.Enabled = false;
            this.fgHole.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fgHole.ForeColor = System.Drawing.Color.Gray;
            this.fgHole.HighLight = C1.Win.C1FlexGrid.HighLightEnum.WithFocus;
            this.fgHole.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgHole.Location = new System.Drawing.Point(18, 98);
            this.fgHole.Name = "fgHole";
            this.fgHole.Rows.Count = 5;
            this.fgHole.Rows.DefaultSize = 17;
            this.fgHole.Size = new System.Drawing.Size(250, 100);
            this.fgHole.StyleInfo = resources.GetString("fgHole.StyleInfo");
            this.fgHole.TabIndex = 4;
            this.fgHole.Tree.LineColor = System.Drawing.Color.Gray;
            this.fgHole.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fgHole_BeforeEdit);
            this.fgHole.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fgHole_AfterEdit);
            this.fgHole.AfterDeleteRow += new C1.Win.C1FlexGrid.RowColEventHandler(this.fgHole_AfterDeleteRow);
            // 
            // cbHoleSize
            // 
            this.cbHoleSize.AutoSize = true;
            this.cbHoleSize.Enabled = false;
            this.cbHoleSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbHoleSize.Location = new System.Drawing.Point(18, 208);
            this.cbHoleSize.Name = "cbHoleSize";
            this.cbHoleSize.Size = new System.Drawing.Size(126, 21);
            this.cbHoleSize.TabIndex = 4;
            this.cbHoleSize.Text = "Use ACAL Tool";
            this.cbHoleSize.UseVisualStyleBackColor = true;
            this.cbHoleSize.CheckedChanged += new System.EventHandler(this.cbHoleSize_CheckedChanged);
            // 
            // rbMultiHole
            // 
            this.rbMultiHole.AutoSize = true;
            this.rbMultiHole.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMultiHole.Location = new System.Drawing.Point(79, 22);
            this.rbMultiHole.Name = "rbMultiHole";
            this.rbMultiHole.Size = new System.Drawing.Size(77, 21);
            this.rbMultiHole.TabIndex = 1;
            this.rbMultiHole.TabStop = true;
            this.rbMultiHole.Text = "Multiple";
            this.rbMultiHole.UseVisualStyleBackColor = true;
            // 
            // rbSingleHole
            // 
            this.rbSingleHole.AutoSize = true;
            this.rbSingleHole.Checked = true;
            this.rbSingleHole.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSingleHole.Location = new System.Drawing.Point(14, 22);
            this.rbSingleHole.Name = "rbSingleHole";
            this.rbSingleHole.Size = new System.Drawing.Size(68, 21);
            this.rbSingleHole.TabIndex = 0;
            this.rbSingleHole.TabStop = true;
            this.rbSingleHole.Text = "Single";
            this.rbSingleHole.UseVisualStyleBackColor = true;
            this.rbSingleHole.CheckedChanged += new System.EventHandler(this.rbSingleHole_CheckedChanged);
            // 
            // tbSingleHz
            // 
            this.tbSingleHz.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSingleHz.Location = new System.Drawing.Point(18, 68);
            this.tbSingleHz.Name = "tbSingleHz";
            this.tbSingleHz.Size = new System.Drawing.Size(125, 23);
            this.tbSingleHz.TabIndex = 3;
            this.tbSingleHz.TextChanged += new System.EventHandler(this.tbSingleHz_TextChanged);
            // 
            // tbMud
            // 
            this.tbMud.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMud.Location = new System.Drawing.Point(116, 264);
            this.tbMud.Name = "tbMud";
            this.tbMud.Size = new System.Drawing.Size(138, 23);
            this.tbMud.TabIndex = 5;
            this.tbMud.TextChanged += new System.EventHandler(this.tbMud_TextChanged);
            // 
            // lbMudWeight
            // 
            this.lbMudWeight.BackColor = System.Drawing.Color.Transparent;
            this.lbMudWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMudWeight.Location = new System.Drawing.Point(4, 267);
            this.lbMudWeight.Name = "lbMudWeight";
            this.lbMudWeight.Size = new System.Drawing.Size(85, 17);
            this.lbMudWeight.TabIndex = 30;
            this.lbMudWeight.Text = "Mud Wt. (lb)";
            this.lbMudWeight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSingleHoleSize
            // 
            this.lblSingleHoleSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSingleHoleSize.Location = new System.Drawing.Point(14, 50);
            this.lblSingleHoleSize.Name = "lblSingleHoleSize";
            this.lblSingleHoleSize.Size = new System.Drawing.Size(100, 15);
            this.lblSingleHoleSize.TabIndex = 2;
            this.lblSingleHoleSize.Text = "Hole Size";
            this.lblSingleHoleSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gbDrillstringType
            // 
            this.gbDrillstringType.Controls.Add(this.plRegulus);
            this.gbDrillstringType.Controls.Add(this.plGeo);
            this.gbDrillstringType.Controls.Add(this.plV);
            this.gbDrillstringType.Controls.Add(this.plRotary);
            this.gbDrillstringType.Controls.Add(this.plMotor);
            this.gbDrillstringType.Controls.Add(this.plEZ);
            this.gbDrillstringType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbDrillstringType.Location = new System.Drawing.Point(8, 189);
            this.gbDrillstringType.Name = "gbDrillstringType";
            this.gbDrillstringType.Size = new System.Drawing.Size(224, 133);
            this.gbDrillstringType.TabIndex = 1;
            this.gbDrillstringType.TabStop = false;
            this.gbDrillstringType.Text = "Tool Type";
            // 
            // plRegulus
            // 
            this.plRegulus.Controls.Add(this.label24);
            this.plRegulus.Controls.Add(this._tbPadPos);
            this.plRegulus.Controls.Add(this._tbRssForce);
            this.plRegulus.Controls.Add(this.label23);
            this.plRegulus.Controls.Add(this._tbWobLoss);
            this.plRegulus.Controls.Add(this.label21);
            this.plRegulus.Controls.Add(this._tbHoleOvg);
            this.plRegulus.Controls.Add(this.label20);
            this.plRegulus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plRegulus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.plRegulus.Location = new System.Drawing.Point(3, 19);
            this.plRegulus.Name = "plRegulus";
            this.plRegulus.Size = new System.Drawing.Size(218, 111);
            this.plRegulus.TabIndex = 26;
            // 
            // label24
            // 
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(77, 85);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(41, 15);
            this.label24.TabIndex = 14;
            this.label24.Text = "Pad";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _tbPadPos
            // 
            this._tbPadPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tbPadPos.Location = new System.Drawing.Point(125, 85);
            this._tbPadPos.Name = "_tbPadPos";
            this._tbPadPos.Size = new System.Drawing.Size(62, 23);
            this._tbPadPos.TabIndex = 13;
            this._tbPadPos.Text = "4";
            // 
            // _tbRssForce
            // 
            this._tbRssForce.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tbRssForce.Location = new System.Drawing.Point(125, 59);
            this._tbRssForce.Name = "_tbRssForce";
            this._tbRssForce.Size = new System.Drawing.Size(62, 23);
            this._tbRssForce.TabIndex = 11;
            this._tbRssForce.Text = "2000";
            // 
            // label23
            // 
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(47, 62);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(71, 15);
            this.label23.TabIndex = 10;
            this.label23.Text = "RSSF (lb)";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _tbWobLoss
            // 
            this._tbWobLoss.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tbWobLoss.Location = new System.Drawing.Point(125, 31);
            this._tbWobLoss.Name = "_tbWobLoss";
            this._tbWobLoss.Size = new System.Drawing.Size(62, 23);
            this._tbWobLoss.TabIndex = 7;
            this._tbWobLoss.Text = "0";
            // 
            // label21
            // 
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(18, 33);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(100, 15);
            this.label21.TabIndex = 6;
            this.label21.Text = "WOB Loss (%)";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _tbHoleOvg
            // 
            this._tbHoleOvg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tbHoleOvg.Location = new System.Drawing.Point(125, 6);
            this._tbHoleOvg.Name = "_tbHoleOvg";
            this._tbHoleOvg.Size = new System.Drawing.Size(62, 23);
            this._tbHoleOvg.TabIndex = 5;
            this._tbHoleOvg.Text = "0";
            // 
            // label20
            // 
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(25, 9);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(100, 15);
            this.label20.TabIndex = 4;
            this.label20.Text = "Hole Ovg (in)";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plGeo
            // 
            this.plGeo.Controls.Add(this.ckEDL);
            this.plGeo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plGeo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.plGeo.Location = new System.Drawing.Point(3, 19);
            this.plGeo.Name = "plGeo";
            this.plGeo.Size = new System.Drawing.Size(218, 111);
            this.plGeo.TabIndex = 25;
            // 
            // ckEDL
            // 
            this.ckEDL.AutoSize = true;
            this.ckEDL.Location = new System.Drawing.Point(11, 10);
            this.ckEDL.Name = "ckEDL";
            this.ckEDL.Size = new System.Drawing.Size(57, 21);
            this.ckEDL.TabIndex = 0;
            this.ckEDL.Text = "EDL";
            this.ckEDL.UseVisualStyleBackColor = true;
            // 
            // plV
            // 
            this.plV.Controls.Add(this.lbMPF);
            this.plV.Controls.Add(this.tbMPF);
            this.plV.Controls.Add(this.lbMPE);
            this.plV.Controls.Add(this.tbMPE);
            this.plV.Controls.Add(this.lbAPE);
            this.plV.Controls.Add(this.tbAPE);
            this.plV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.plV.Location = new System.Drawing.Point(3, 19);
            this.plV.Name = "plV";
            this.plV.Size = new System.Drawing.Size(218, 111);
            this.plV.TabIndex = 24;
            // 
            // lbMPF
            // 
            this.lbMPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMPF.Location = new System.Drawing.Point(18, 8);
            this.lbMPF.Name = "lbMPF";
            this.lbMPF.Size = new System.Drawing.Size(127, 29);
            this.lbMPF.TabIndex = 14;
            this.lbMPF.Text = "Max Pad Force (lbf)";
            this.lbMPF.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbMPF
            // 
            this.tbMPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMPF.Location = new System.Drawing.Point(146, 12);
            this.tbMPF.Name = "tbMPF";
            this.tbMPF.Size = new System.Drawing.Size(53, 23);
            this.tbMPF.TabIndex = 12;
            // 
            // lbMPE
            // 
            this.lbMPE.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMPE.Location = new System.Drawing.Point(18, 37);
            this.lbMPE.Name = "lbMPE";
            this.lbMPE.Size = new System.Drawing.Size(127, 29);
            this.lbMPE.TabIndex = 16;
            this.lbMPE.Text = "Max Pad Extent (in)";
            this.lbMPE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbMPE
            // 
            this.tbMPE.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMPE.Location = new System.Drawing.Point(146, 40);
            this.tbMPE.Name = "tbMPE";
            this.tbMPE.Size = new System.Drawing.Size(53, 23);
            this.tbMPE.TabIndex = 11;
            // 
            // lbAPE
            // 
            this.lbAPE.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAPE.Location = new System.Drawing.Point(18, 67);
            this.lbAPE.Name = "lbAPE";
            this.lbAPE.Size = new System.Drawing.Size(127, 29);
            this.lbAPE.TabIndex = 15;
            this.lbAPE.Text = "Actual Pad Ext. (in)";
            this.lbAPE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbAPE
            // 
            this.tbAPE.Enabled = false;
            this.tbAPE.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbAPE.Location = new System.Drawing.Point(146, 70);
            this.tbAPE.Name = "tbAPE";
            this.tbAPE.ReadOnly = true;
            this.tbAPE.Size = new System.Drawing.Size(53, 23);
            this.tbAPE.TabIndex = 13;
            // 
            // plRotary
            // 
            this.plRotary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plRotary.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.plRotary.Location = new System.Drawing.Point(3, 19);
            this.plRotary.Name = "plRotary";
            this.plRotary.Size = new System.Drawing.Size(218, 111);
            this.plRotary.TabIndex = 22;
            // 
            // plMotor
            // 
            this.plMotor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plMotor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.plMotor.Location = new System.Drawing.Point(3, 19);
            this.plMotor.Name = "plMotor";
            this.plMotor.Size = new System.Drawing.Size(218, 111);
            this.plMotor.TabIndex = 0;
            // 
            // plEZ
            // 
            this.plEZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plEZ.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.plEZ.Location = new System.Drawing.Point(3, 19);
            this.plEZ.Name = "plEZ";
            this.plEZ.Padding = new System.Windows.Forms.Padding(6);
            this.plEZ.Size = new System.Drawing.Size(218, 111);
            this.plEZ.TabIndex = 23;
            // 
            // gbSurvey
            // 
            this.gbSurvey.Controls.Add(this.groupBox6);
            this.gbSurvey.Controls.Add(this.groupBox4);
            this.gbSurvey.Controls.Add(this.groupBox1);
            this.gbSurvey.Controls.Add(this.rbDualSurvey);
            this.gbSurvey.Controls.Add(this.rbSingleSurvey);
            this.gbSurvey.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSurvey.Location = new System.Drawing.Point(239, 2);
            this.gbSurvey.Name = "gbSurvey";
            this.gbSurvey.Size = new System.Drawing.Size(804, 393);
            this.gbSurvey.TabIndex = 3;
            this.gbSurvey.TabStop = false;
            this.gbSurvey.Text = "Sag Correction";
            this.gbSurvey.Resize += new System.EventHandler(this.gbSurvey_Resize);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.label18);
            this.groupBox6.Controls.Add(this.label19);
            this.groupBox6.Controls.Add(this.label16);
            this.groupBox6.Controls.Add(this.label17);
            this.groupBox6.Controls.Add(this.tbSvyToolfaceRec);
            this.groupBox6.Controls.Add(this.cbSvyDeflec);
            this.groupBox6.Controls.Add(this.cbSvyToolface);
            this.groupBox6.Controls.Add(this.tbSvyDeflecRec);
            this.groupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox6.Location = new System.Drawing.Point(10, 300);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(487, 85);
            this.groupBox6.TabIndex = 58;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Geo-Pilot Parameters";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(41, 55);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(121, 17);
            this.label18.TabIndex = 36;
            this.label18.Text = "Deflection Record";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(48, 24);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(113, 17);
            this.label19.TabIndex = 35;
            this.label19.Text = "Toolface Record";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(294, 55);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(40, 17);
            this.label16.TabIndex = 34;
            this.label16.Text = "Desc";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(294, 24);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(40, 17);
            this.label17.TabIndex = 33;
            this.label17.Text = "Desc";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbSvyToolfaceRec
            // 
            this.tbSvyToolfaceRec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tbSvyToolfaceRec.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSvyToolfaceRec.FormattingEnabled = true;
            this.tbSvyToolfaceRec.Items.AddRange(new object[] {
            "GP Toolface",
            "GP Bit Toolface"});
            this.tbSvyToolfaceRec.Location = new System.Drawing.Point(160, 20);
            this.tbSvyToolfaceRec.Name = "tbSvyToolfaceRec";
            this.tbSvyToolfaceRec.Size = new System.Drawing.Size(127, 25);
            this.tbSvyToolfaceRec.TabIndex = 6;
            this.tbSvyToolfaceRec.SelectedIndexChanged += new System.EventHandler(this.tbSvyToolfaceRec_SelectedIndexChanged);
            this.tbSvyToolfaceRec.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.tbSvyToolfaceRec_MouseWheel);
            // 
            // cbSvyDeflec
            // 
            this.cbSvyDeflec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSvyDeflec.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvyDeflec.FormattingEnabled = true;
            this.cbSvyDeflec.Location = new System.Drawing.Point(340, 52);
            this.cbSvyDeflec.Name = "cbSvyDeflec";
            this.cbSvyDeflec.Size = new System.Drawing.Size(127, 25);
            this.cbSvyDeflec.TabIndex = 9;
            this.cbSvyDeflec.SelectedIndexChanged += new System.EventHandler(this.cbSvyDeflec_SelectedIndexChanged);
            this.cbSvyDeflec.EnabledChanged += new System.EventHandler(this.cbSvyDeflec_EnabledChanged);
            this.cbSvyDeflec.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.cbSvyDeflec_MouseWheel);
            // 
            // cbSvyToolface
            // 
            this.cbSvyToolface.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSvyToolface.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvyToolface.FormattingEnabled = true;
            this.cbSvyToolface.Location = new System.Drawing.Point(340, 21);
            this.cbSvyToolface.Name = "cbSvyToolface";
            this.cbSvyToolface.Size = new System.Drawing.Size(127, 25);
            this.cbSvyToolface.TabIndex = 7;
            this.cbSvyToolface.SelectedIndexChanged += new System.EventHandler(this.cbSvyToolface_SelectedIndexChanged);
            this.cbSvyToolface.EnabledChanged += new System.EventHandler(this.cbSvyToolface_EnabledChanged);
            this.cbSvyToolface.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.cbSvyToolface_MouseWheel);
            // 
            // tbSvyDeflecRec
            // 
            this.tbSvyDeflecRec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tbSvyDeflecRec.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSvyDeflecRec.Items.AddRange(new object[] {
            "GP Deflection",
            "GP RT"});
            this.tbSvyDeflecRec.Location = new System.Drawing.Point(160, 51);
            this.tbSvyDeflecRec.Name = "tbSvyDeflecRec";
            this.tbSvyDeflecRec.Size = new System.Drawing.Size(127, 25);
            this.tbSvyDeflecRec.TabIndex = 8;
            this.tbSvyDeflecRec.SelectedIndexChanged += new System.EventHandler(this.tbSvyDeflecRec_SelectedIndexChanged);
            this.tbSvyDeflecRec.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.tbSvyDeflecRec_MouseWheel);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cbSvyTFDesc2);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.lbWarning2);
            this.groupBox4.Controls.Add(this.tbSvyStart2);
            this.groupBox4.Controls.Add(this.cbSvyOutput2);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.tbSvyBit2);
            this.groupBox4.Controls.Add(this.tbSvyEnd2);
            this.groupBox4.Controls.Add(this.cbSvyInput2);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.lblStoB2);
            this.groupBox4.Controls.Add(this.cbSvySensor2);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(257, 37);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(240, 260);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Second Survey";
            // 
            // cbSvyTFDesc2
            // 
            this.cbSvyTFDesc2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSvyTFDesc2.Enabled = false;
            this.cbSvyTFDesc2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvyTFDesc2.Location = new System.Drawing.Point(92, 45);
            this.cbSvyTFDesc2.Name = "cbSvyTFDesc2";
            this.cbSvyTFDesc2.Size = new System.Drawing.Size(128, 25);
            this.cbSvyTFDesc2.TabIndex = 65;
            this.cbSvyTFDesc2.SelectionChangeCommitted += new System.EventHandler(this.cbSvyInput2_SelectionChangeCommitted);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(8, 50);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(83, 17);
            this.label9.TabIndex = 66;
            this.label9.Text = "Toolface #2";
            // 
            // lbWarning2
            // 
            this.lbWarning2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lbWarning2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWarning2.ForeColor = System.Drawing.Color.Red;
            this.lbWarning2.Location = new System.Drawing.Point(30, 218);
            this.lbWarning2.Name = "lbWarning2";
            this.lbWarning2.Size = new System.Drawing.Size(198, 35);
            this.lbWarning2.TabIndex = 61;
            this.lbWarning2.Text = "Warning: Surveys require at least 2 survey points to process";
            this.lbWarning2.Visible = false;
            // 
            // tbSvyStart2
            // 
            this.tbSvyStart2.Enabled = false;
            this.tbSvyStart2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSvyStart2.Location = new System.Drawing.Point(94, 162);
            this.tbSvyStart2.Name = "tbSvyStart2";
            this.tbSvyStart2.Size = new System.Drawing.Size(127, 23);
            this.tbSvyStart2.TabIndex = 4;
            this.tbSvyStart2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tbSvyStart2.TextChanged += new System.EventHandler(this.tbSvyStart2_TextChanged);
            this.tbSvyStart2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbSvyStart2_KeyDown);
            this.tbSvyStart2.MouseEnter += new System.EventHandler(this.tbSvyStart2_MouseEnter);
            // 
            // cbSvyOutput2
            // 
            this.cbSvyOutput2.Enabled = false;
            this.cbSvyOutput2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvyOutput2.Items.AddRange(new object[] {
            "GP Deflection",
            "GP RT"});
            this.cbSvyOutput2.Location = new System.Drawing.Point(94, 75);
            this.cbSvyOutput2.Name = "cbSvyOutput2";
            this.cbSvyOutput2.Size = new System.Drawing.Size(127, 25);
            this.cbSvyOutput2.TabIndex = 1;
            this.cbSvyOutput2.SelectedIndexChanged += new System.EventHandler(this.cbSvyOutput2_SelectedIndexChanged);
            this.cbSvyOutput2.EnabledChanged += new System.EventHandler(this.cbSvyOutput2_EnabledChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(34, 165);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 17);
            this.label5.TabIndex = 63;
            this.label5.Text = "Start (ft)";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbSvyBit2
            // 
            this.tbSvyBit2.Enabled = false;
            this.tbSvyBit2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSvyBit2.Location = new System.Drawing.Point(94, 134);
            this.tbSvyBit2.Name = "tbSvyBit2";
            this.tbSvyBit2.Size = new System.Drawing.Size(127, 23);
            this.tbSvyBit2.TabIndex = 3;
            this.tbSvyBit2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tbSvyBit2.EnabledChanged += new System.EventHandler(this.tbSvyBit2_EnabledChanged);
            this.tbSvyBit2.TextChanged += new System.EventHandler(this.tbSvyBit2_TextChanged);
            // 
            // tbSvyEnd2
            // 
            this.tbSvyEnd2.Enabled = false;
            this.tbSvyEnd2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSvyEnd2.Location = new System.Drawing.Point(94, 190);
            this.tbSvyEnd2.Name = "tbSvyEnd2";
            this.tbSvyEnd2.Size = new System.Drawing.Size(127, 23);
            this.tbSvyEnd2.TabIndex = 5;
            this.tbSvyEnd2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tbSvyEnd2.TextChanged += new System.EventHandler(this.tbSvyEnd2_TextChanged);
            this.tbSvyEnd2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbSvyEnd2_KeyDown);
            this.tbSvyEnd2.MouseEnter += new System.EventHandler(this.tbSvyEnd2_MouseEnter);
            // 
            // cbSvyInput2
            // 
            this.cbSvyInput2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSvyInput2.Enabled = false;
            this.cbSvyInput2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvyInput2.Location = new System.Drawing.Point(94, 16);
            this.cbSvyInput2.Name = "cbSvyInput2";
            this.cbSvyInput2.Size = new System.Drawing.Size(127, 25);
            this.cbSvyInput2.TabIndex = 0;
            this.cbSvyInput2.SelectedIndexChanged += new System.EventHandler(this.cbSvyInput2_SelectedIndexChanged);
            this.cbSvyInput2.SelectionChangeCommitted += new System.EventHandler(this.cbSvyInput2_SelectionChangeCommitted);
            this.cbSvyInput2.EnabledChanged += new System.EventHandler(this.cbSvyInput2_EnabledChanged);
            this.cbSvyInput2.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.cbSvyInput2_MouseWheel);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(38, 194);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 17);
            this.label7.TabIndex = 64;
            this.label7.Text = "End (ft)";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStoB2
            // 
            this.lblStoB2.AutoSize = true;
            this.lblStoB2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStoB2.Location = new System.Drawing.Point(6, 137);
            this.lblStoB2.Name = "lblStoB2";
            this.lblStoB2.Size = new System.Drawing.Size(89, 17);
            this.lblStoB2.TabIndex = 51;
            this.lblStoB2.Text = "Svy to Bit (ft)";
            this.lblStoB2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbSvySensor2
            // 
            this.cbSvySensor2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSvySensor2.Enabled = false;
            this.cbSvySensor2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvySensor2.FormattingEnabled = true;
            this.cbSvySensor2.Location = new System.Drawing.Point(94, 105);
            this.cbSvySensor2.Name = "cbSvySensor2";
            this.cbSvySensor2.Size = new System.Drawing.Size(127, 25);
            this.cbSvySensor2.TabIndex = 2;
            this.cbSvySensor2.SelectedIndexChanged += new System.EventHandler(this.cbSvySensor2_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(30, 20);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(59, 17);
            this.label13.TabIndex = 49;
            this.label13.Text = "Input #2";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(20, 80);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(71, 17);
            this.label11.TabIndex = 50;
            this.label11.Text = "Output #2";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(19, 110);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(73, 17);
            this.label12.TabIndex = 60;
            this.label12.Text = "Sensor #2";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbSvyTFDesc1);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.lbWarning1);
            this.groupBox1.Controls.Add(this.tbSvyStart);
            this.groupBox1.Controls.Add(this.cbSvyInput1);
            this.groupBox1.Controls.Add(this.lblEndDepth);
            this.groupBox1.Controls.Add(this.lblInput);
            this.groupBox1.Controls.Add(this.lblOutput);
            this.groupBox1.Controls.Add(this.lblStoB);
            this.groupBox1.Controls.Add(this.tbSvyEnd);
            this.groupBox1.Controls.Add(this.lblSartDepth);
            this.groupBox1.Controls.Add(this.tbSvyBit1);
            this.groupBox1.Controls.Add(this.cbSvyOutput1);
            this.groupBox1.Controls.Add(this.lblSensor);
            this.groupBox1.Controls.Add(this.cbSvySensor1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(10, 37);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(240, 260);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "First Survey";
            // 
            // cbSvyTFDesc1
            // 
            this.cbSvyTFDesc1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSvyTFDesc1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvyTFDesc1.Location = new System.Drawing.Point(94, 45);
            this.cbSvyTFDesc1.Name = "cbSvyTFDesc1";
            this.cbSvyTFDesc1.Size = new System.Drawing.Size(127, 25);
            this.cbSvyTFDesc1.TabIndex = 62;
            this.cbSvyTFDesc1.SelectionChangeCommitted += new System.EventHandler(this.cbSvyInput1_SelectionChangeCommitted);
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(13, 48);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(73, 15);
            this.label8.TabIndex = 61;
            this.label8.Text = "Toolface";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbWarning1
            // 
            this.lbWarning1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lbWarning1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbWarning1.ForeColor = System.Drawing.Color.Red;
            this.lbWarning1.Location = new System.Drawing.Point(29, 218);
            this.lbWarning1.Name = "lbWarning1";
            this.lbWarning1.Size = new System.Drawing.Size(198, 35);
            this.lbWarning1.TabIndex = 60;
            this.lbWarning1.Text = "Warning: Surveys require at least 2 survey points to process";
            this.lbWarning1.Visible = false;
            // 
            // tbSvyStart
            // 
            this.tbSvyStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSvyStart.Location = new System.Drawing.Point(94, 162);
            this.tbSvyStart.Name = "tbSvyStart";
            this.tbSvyStart.Size = new System.Drawing.Size(127, 23);
            this.tbSvyStart.TabIndex = 5;
            this.tbSvyStart.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tbSvyStart.TextChanged += new System.EventHandler(this.tbSvyStart_TextChanged);
            this.tbSvyStart.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbSvyStart_KeyDown);
            this.tbSvyStart.MouseEnter += new System.EventHandler(this.tbSvyStart_MouseEnter);
            // 
            // cbSvyInput1
            // 
            this.cbSvyInput1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSvyInput1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvyInput1.Location = new System.Drawing.Point(94, 16);
            this.cbSvyInput1.Name = "cbSvyInput1";
            this.cbSvyInput1.Size = new System.Drawing.Size(127, 25);
            this.cbSvyInput1.TabIndex = 1;
            this.cbSvyInput1.SelectedIndexChanged += new System.EventHandler(this.cbSvyInput1_SelectedIndexChanged);
            this.cbSvyInput1.SelectionChangeCommitted += new System.EventHandler(this.cbSvyInput1_SelectionChangeCommitted);
            this.cbSvyInput1.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.cbSvyInput1_MouseWheel);
            // 
            // lblEndDepth
            // 
            this.lblEndDepth.AutoSize = true;
            this.lblEndDepth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDepth.Location = new System.Drawing.Point(37, 193);
            this.lblEndDepth.Name = "lblEndDepth";
            this.lblEndDepth.Size = new System.Drawing.Size(55, 17);
            this.lblEndDepth.TabIndex = 26;
            this.lblEndDepth.Text = "End (ft)";
            this.lblEndDepth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInput
            // 
            this.lblInput.BackColor = System.Drawing.Color.Transparent;
            this.lblInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInput.Location = new System.Drawing.Point(13, 20);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(73, 15);
            this.lblInput.TabIndex = 22;
            this.lblInput.Text = "Input";
            this.lblInput.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOutput
            // 
            this.lblOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutput.Location = new System.Drawing.Point(13, 76);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(73, 15);
            this.lblOutput.TabIndex = 23;
            this.lblOutput.Text = "Output";
            this.lblOutput.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblStoB
            // 
            this.lblStoB.AutoSize = true;
            this.lblStoB.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStoB.Location = new System.Drawing.Point(6, 135);
            this.lblStoB.Name = "lblStoB";
            this.lblStoB.Size = new System.Drawing.Size(89, 17);
            this.lblStoB.TabIndex = 24;
            this.lblStoB.Text = "Svy to Bit (ft)";
            this.lblStoB.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbSvyEnd
            // 
            this.tbSvyEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSvyEnd.Location = new System.Drawing.Point(94, 190);
            this.tbSvyEnd.Name = "tbSvyEnd";
            this.tbSvyEnd.Size = new System.Drawing.Size(127, 23);
            this.tbSvyEnd.TabIndex = 6;
            this.tbSvyEnd.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tbSvyEnd.TextChanged += new System.EventHandler(this.tbSvyEnd_TextChanged);
            this.tbSvyEnd.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbSvyEnd_KeyDown);
            this.tbSvyEnd.MouseEnter += new System.EventHandler(this.tbSvyEnd_MouseEnter);
            // 
            // lblSartDepth
            // 
            this.lblSartDepth.AutoSize = true;
            this.lblSartDepth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSartDepth.Location = new System.Drawing.Point(34, 164);
            this.lblSartDepth.Name = "lblSartDepth";
            this.lblSartDepth.Size = new System.Drawing.Size(60, 17);
            this.lblSartDepth.TabIndex = 25;
            this.lblSartDepth.Text = "Start (ft)";
            this.lblSartDepth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tbSvyBit1
            // 
            this.tbSvyBit1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbSvyBit1.Location = new System.Drawing.Point(94, 133);
            this.tbSvyBit1.Name = "tbSvyBit1";
            this.tbSvyBit1.Size = new System.Drawing.Size(127, 23);
            this.tbSvyBit1.TabIndex = 4;
            this.tbSvyBit1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tbSvyBit1.TextChanged += new System.EventHandler(this.tbSvyBit1_TextChanged);
            // 
            // cbSvyOutput1
            // 
            this.cbSvyOutput1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvyOutput1.Location = new System.Drawing.Point(94, 74);
            this.cbSvyOutput1.Name = "cbSvyOutput1";
            this.cbSvyOutput1.Size = new System.Drawing.Size(127, 25);
            this.cbSvyOutput1.TabIndex = 2;
            this.cbSvyOutput1.SelectedIndexChanged += new System.EventHandler(this.cbSvyOutput1_SelectedIndexChanged);
            // 
            // lblSensor
            // 
            this.lblSensor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSensor.Location = new System.Drawing.Point(13, 106);
            this.lblSensor.Name = "lblSensor";
            this.lblSensor.Size = new System.Drawing.Size(73, 15);
            this.lblSensor.TabIndex = 59;
            this.lblSensor.Text = "Sensor";
            this.lblSensor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbSvySensor1
            // 
            this.cbSvySensor1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSvySensor1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSvySensor1.Location = new System.Drawing.Point(94, 104);
            this.cbSvySensor1.Name = "cbSvySensor1";
            this.cbSvySensor1.Size = new System.Drawing.Size(127, 25);
            this.cbSvySensor1.TabIndex = 3;
            this.cbSvySensor1.SelectedIndexChanged += new System.EventHandler(this.cbSvySensor1_SelectedIndexChanged);
            // 
            // rbDualSurvey
            // 
            this.rbDualSurvey.AutoSize = true;
            this.rbDualSurvey.Enabled = false;
            this.rbDualSurvey.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbDualSurvey.Location = new System.Drawing.Point(280, 16);
            this.rbDualSurvey.Name = "rbDualSurvey";
            this.rbDualSurvey.Size = new System.Drawing.Size(106, 21);
            this.rbDualSurvey.TabIndex = 1;
            this.rbDualSurvey.Text = "Dual Survey";
            this.rbDualSurvey.UseVisualStyleBackColor = true;
            // 
            // rbSingleSurvey
            // 
            this.rbSingleSurvey.AutoSize = true;
            this.rbSingleSurvey.Checked = true;
            this.rbSingleSurvey.Enabled = false;
            this.rbSingleSurvey.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSingleSurvey.Location = new System.Drawing.Point(94, 16);
            this.rbSingleSurvey.Name = "rbSingleSurvey";
            this.rbSingleSurvey.Size = new System.Drawing.Size(116, 21);
            this.rbSingleSurvey.TabIndex = 0;
            this.rbSingleSurvey.TabStop = true;
            this.rbSingleSurvey.Text = "Single Survey";
            this.rbSingleSurvey.UseVisualStyleBackColor = true;
            this.rbSingleSurvey.CheckedChanged += new System.EventHandler(this.rbSingleSurvey_CheckedChanged);
            // 
            // geoControl
            // 
            this.geoControl.AllowEditing = false;
            this.geoControl.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.geoControl.BitLast = false;
            this.geoControl.Columns = "{}";
            this.geoControl.EndingComponentID = -1;
            this.geoControl.FloatInstalled = false;
            this.geoControl.Location = new System.Drawing.Point(416, 2);
            this.geoControl.Name = "geoControl";
            this.geoControl.ReadonlyStatus = true;
            this.geoControl.Size = new System.Drawing.Size(27, 26);
            this.geoControl.TabIndex = 58;
            this.geoControl.Visible = false;
            this.geoControl.FinishLoadingEvent += new System.EventHandler(this.geoControl_FinishLoadingEvent);
            // 
            // error1
            // 
            this.error1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink;
            this.error1.ContainerControl = this;
            // 
            // lbStatus1
            // 
            this.lbStatus1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lbStatus1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStatus1.Location = new System.Drawing.Point(483, 712);
            this.lbStatus1.Name = "lbStatus1";
            this.lbStatus1.Size = new System.Drawing.Size(120, 15);
            this.lbStatus1.TabIndex = 26;
            // 
            // lbStatus2
            // 
            this.lbStatus2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lbStatus2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStatus2.Location = new System.Drawing.Point(633, 713);
            this.lbStatus2.Name = "lbStatus2";
            this.lbStatus2.Size = new System.Drawing.Size(120, 15);
            this.lbStatus2.TabIndex = 27;
            // 
            // tabSurveys
            // 
            this.tabSurveys.Controls.Add(this.tabSurvey1);
            this.tabSurveys.Controls.Add(this.tabSurvey2);
            this.tabSurveys.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSurveys.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabSurveys.Location = new System.Drawing.Point(0, 0);
            this.tabSurveys.Name = "tabSurveys";
            this.tabSurveys.SelectedIndex = 0;
            this.tabSurveys.Size = new System.Drawing.Size(715, 0);
            this.tabSurveys.TabIndex = 1;
            this.tabSurveys.DoubleClick += new System.EventHandler(this.tabSurveys_DoubleClick);
            // 
            // tabSurvey1
            // 
            this.tabSurvey1.Controls.Add(this.fgSurvey1);
            this.tabSurvey1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabSurvey1.Location = new System.Drawing.Point(4, 26);
            this.tabSurvey1.Name = "tabSurvey1";
            this.tabSurvey1.Padding = new System.Windows.Forms.Padding(3);
            this.tabSurvey1.Size = new System.Drawing.Size(707, 0);
            this.tabSurvey1.TabIndex = 0;
            this.tabSurvey1.Text = "Survey";
            this.tabSurvey1.UseVisualStyleBackColor = true;
            // 
            // fgSurvey1
            // 
            this.fgSurvey1.AllowEditing = false;
            this.fgSurvey1.AutoClipboard = true;
            this.fgSurvey1.ColumnInfo = resources.GetString("fgSurvey1.ColumnInfo");
            this.fgSurvey1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgSurvey1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fgSurvey1.Location = new System.Drawing.Point(3, 3);
            this.fgSurvey1.Name = "fgSurvey1";
            this.fgSurvey1.Rows.Count = 20;
            this.fgSurvey1.Rows.DefaultSize = 17;
            this.fgSurvey1.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.RowRange;
            this.fgSurvey1.Size = new System.Drawing.Size(701, 0);
            this.fgSurvey1.StyleInfo = resources.GetString("fgSurvey1.StyleInfo");
            this.fgSurvey1.TabIndex = 9;
            this.fgSurvey1.TabStop = false;
            this.fgSurvey1.DoubleClick += new System.EventHandler(this.fgSurvey1_DoubleClick);
            // 
            // tabSurvey2
            // 
            this.tabSurvey2.Controls.Add(this.fgSurvey2);
            this.tabSurvey2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabSurvey2.Location = new System.Drawing.Point(4, 26);
            this.tabSurvey2.Name = "tabSurvey2";
            this.tabSurvey2.Padding = new System.Windows.Forms.Padding(3);
            this.tabSurvey2.Size = new System.Drawing.Size(707, 0);
            this.tabSurvey2.TabIndex = 1;
            this.tabSurvey2.Text = "Survey #2";
            this.tabSurvey2.UseVisualStyleBackColor = true;
            // 
            // fgSurvey2
            // 
            this.fgSurvey2.AllowEditing = false;
            this.fgSurvey2.AutoClipboard = true;
            this.fgSurvey2.ColumnInfo = resources.GetString("fgSurvey2.ColumnInfo");
            this.fgSurvey2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgSurvey2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fgSurvey2.Location = new System.Drawing.Point(3, 3);
            this.fgSurvey2.Name = "fgSurvey2";
            this.fgSurvey2.Rows.Count = 20;
            this.fgSurvey2.Rows.DefaultSize = 17;
            this.fgSurvey2.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.RowRange;
            this.fgSurvey2.Size = new System.Drawing.Size(701, 0);
            this.fgSurvey2.StyleInfo = resources.GetString("fgSurvey2.StyleInfo");
            this.fgSurvey2.TabIndex = 10;
            // 
            // panelLeftTop
            // 
            this.panelLeftTop.AutoScroll = true;
            this.panelLeftTop.Controls.Add(this.panel2);
            this.panelLeftTop.Controls.Add(this.splitter2);
            this.panelLeftTop.Controls.Add(this.plConfig);
            this.panelLeftTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeftTop.Location = new System.Drawing.Point(0, 55);
            this.panelLeftTop.MinimumSize = new System.Drawing.Size(0, 230);
            this.panelLeftTop.Name = "panelLeftTop";
            this.panelLeftTop.Size = new System.Drawing.Size(715, 408);
            this.panelLeftTop.TabIndex = 32;
            this.panelLeftTop.Resize += new System.EventHandler(this.panelLeftTop_Resize);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.btnExtend);
            this.panel2.Controls.Add(this.tabSurveys);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 403);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(715, 5);
            this.panel2.TabIndex = 24;
            // 
            // btnExtend
            // 
            this.btnExtend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExtend.BackColor = System.Drawing.SystemColors.Control;
            this.btnExtend.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnExtend.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnExtend.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExtend.ImageIndex = 0;
            this.btnExtend.ImageList = this.imagebutton;
            this.btnExtend.Location = new System.Drawing.Point(626, 3);
            this.btnExtend.Name = "btnExtend";
            this.btnExtend.Size = new System.Drawing.Size(87, 17);
            this.btnExtend.TabIndex = 10;
            this.btnExtend.UseVisualStyleBackColor = false;
            this.btnExtend.Click += new System.EventHandler(this.btnExtend_Click);
            // 
            // imagebutton
            // 
            this.imagebutton.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imagebutton.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imagebutton.ImageStream")));
            this.imagebutton.TransparentColor = System.Drawing.Color.Transparent;
            this.imagebutton.Images.SetKeyName(0, "up_button.gif");
            this.imagebutton.Images.SetKeyName(1, "down_button.gif");
            // 
            // label15
            // 
            this.label15.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label15.ForeColor = System.Drawing.Color.Blue;
            this.label15.Location = new System.Drawing.Point(0, -14);
            this.label15.Name = "label15";
            this.label15.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.label15.Size = new System.Drawing.Size(715, 19);
            this.label15.TabIndex = 11;
            this.label15.Text = "*Note: any row marked with an asterik (*) means no solution was found and zero co" +
    "rrection is applied.";
            this.label15.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // splitter2
            // 
            this.splitter2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.splitter2.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitter2.Location = new System.Drawing.Point(0, 399);
            this.splitter2.Name = "splitter2";
            this.splitter2.Size = new System.Drawing.Size(715, 4);
            this.splitter2.TabIndex = 1;
            this.splitter2.TabStop = false;
            this.splitter2.SplitterMoved += new System.Windows.Forms.SplitterEventHandler(this.splitter2_SplitterMoved);
            this.splitter2.DoubleClick += new System.EventHandler(this.splitter2_DoubleClick);
            // 
            // errorProvider
            // 
            this.errorProvider.BlinkRate = 0;
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.panel3);
            this.panel4.Controls.Add(this.plChart);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 463);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(715, 246);
            this.panel4.TabIndex = 59;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.Controls.Add(this.toolStrip1);
            this.panel3.Location = new System.Drawing.Point(624, -2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(84, 25);
            this.panel3.TabIndex = 20;
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbZoomIn,
            this.tsbZoomAll,
            this.tsbPan});
            this.toolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.toolStrip1.Size = new System.Drawing.Size(84, 27);
            this.toolStrip1.TabIndex = 20;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbZoomIn
            // 
            this.tsbZoomIn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbZoomIn.Image = ((System.Drawing.Image)(resources.GetObject("tsbZoomIn.Image")));
            this.tsbZoomIn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbZoomIn.Name = "tsbZoomIn";
            this.tsbZoomIn.Size = new System.Drawing.Size(24, 24);
            this.tsbZoomIn.Text = "toolStripButton1";
            this.tsbZoomIn.ToolTipText = "Zoom In";
            this.tsbZoomIn.Click += new System.EventHandler(this.tsbZoomIn_Click);
            // 
            // tsbZoomAll
            // 
            this.tsbZoomAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbZoomAll.Image = ((System.Drawing.Image)(resources.GetObject("tsbZoomAll.Image")));
            this.tsbZoomAll.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbZoomAll.Name = "tsbZoomAll";
            this.tsbZoomAll.Size = new System.Drawing.Size(24, 24);
            this.tsbZoomAll.Text = "toolStripButton2";
            this.tsbZoomAll.ToolTipText = "Zoom All";
            this.tsbZoomAll.Click += new System.EventHandler(this.tsbZoolAll_Click);
            // 
            // tsbPan
            // 
            this.tsbPan.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbPan.Image = ((System.Drawing.Image)(resources.GetObject("tsbPan.Image")));
            this.tsbPan.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbPan.Name = "tsbPan";
            this.tsbPan.Size = new System.Drawing.Size(24, 24);
            this.tsbPan.Text = "toolStripButton3";
            this.tsbPan.ToolTipText = "Pan";
            this.tsbPan.Click += new System.EventHandler(this.tsbPan_Click);
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.menuView,
            this.helpToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStrip.Size = new System.Drawing.Size(1016, 28);
            this.menuStrip.TabIndex = 60;
            this.menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSave,
            this.menuLoad,
            this.toolStripSeparator4,
            this.menuRun,
            this.menuRealtimeRun,
            this.toolStripMenuItem1,
            this.menuReport,
            this.toolStripMenuItem2,
            this.menuServer,
            this.toolStripMenuItem3,
            this.menuExit});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.ShortcutKeyDisplayString = "F";
            this.fileToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F)));
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(44, 24);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // menuSave
            // 
            this.menuSave.Name = "menuSave";
            this.menuSave.ShortcutKeyDisplayString = "Ctrl+S";
            this.menuSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.menuSave.Size = new System.Drawing.Size(284, 24);
            this.menuSave.Text = "&Save Input Parameters...";
            this.menuSave.Click += new System.EventHandler(this.menuSave_Click);
            // 
            // menuLoad
            // 
            this.menuLoad.Name = "menuLoad";
            this.menuLoad.ShortcutKeyDisplayString = "Ctrl+L";
            this.menuLoad.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L)));
            this.menuLoad.Size = new System.Drawing.Size(284, 24);
            this.menuLoad.Text = "&Load Input Parameters...";
            this.menuLoad.Click += new System.EventHandler(this.menuLoad_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(281, 6);
            // 
            // menuRun
            // 
            this.menuRun.Image = ((System.Drawing.Image)(resources.GetObject("menuRun.Image")));
            this.menuRun.Name = "menuRun";
            this.menuRun.ShortcutKeyDisplayString = "Ctrl+R";
            this.menuRun.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.menuRun.Size = new System.Drawing.Size(284, 24);
            this.menuRun.Text = "&Run";
            this.menuRun.Click += new System.EventHandler(this.menuRun_Click);
            // 
            // menuRealtimeRun
            // 
            this.menuRealtimeRun.Image = ((System.Drawing.Image)(resources.GetObject("menuRealtimeRun.Image")));
            this.menuRealtimeRun.Name = "menuRealtimeRun";
            this.menuRealtimeRun.ShortcutKeyDisplayString = "Ctrl+T";
            this.menuRealtimeRun.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T)));
            this.menuRealtimeRun.Size = new System.Drawing.Size(284, 24);
            this.menuRealtimeRun.Text = "Real &Time Run";
            this.menuRealtimeRun.Click += new System.EventHandler(this.menuRealtimeRun_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(281, 6);
            // 
            // menuReport
            // 
            this.menuReport.Enabled = false;
            this.menuReport.Image = ((System.Drawing.Image)(resources.GetObject("menuReport.Image")));
            this.menuReport.Name = "menuReport";
            this.menuReport.ShortcutKeyDisplayString = "Ctrl+P";
            this.menuReport.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.menuReport.Size = new System.Drawing.Size(284, 24);
            this.menuReport.Text = "Re&port";
            this.menuReport.Click += new System.EventHandler(this.menuReport_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(281, 6);
            // 
            // menuServer
            // 
            this.menuServer.Image = ((System.Drawing.Image)(resources.GetObject("menuServer.Image")));
            this.menuServer.Name = "menuServer";
            this.menuServer.ShortcutKeyDisplayString = "Ctrl+E";
            this.menuServer.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.menuServer.Size = new System.Drawing.Size(284, 24);
            this.menuServer.Text = "S&erver";
            this.menuServer.Click += new System.EventHandler(this.menuServer_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(281, 6);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.ShortcutKeyDisplayString = "Ctrl+X";
            this.menuExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.menuExit.Size = new System.Drawing.Size(284, 24);
            this.menuExit.Text = "E&xit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSetRTParameters,
            this.menuLoadDefaultDrillstring,
            this.menuRefreshWell});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(47, 24);
            this.editToolStripMenuItem.Text = "&Edit";
            // 
            // menuSetRTParameters
            // 
            this.menuSetRTParameters.Image = ((System.Drawing.Image)(resources.GetObject("menuSetRTParameters.Image")));
            this.menuSetRTParameters.Name = "menuSetRTParameters";
            this.menuSetRTParameters.ShortcutKeyDisplayString = "F5";
            this.menuSetRTParameters.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.menuSetRTParameters.Size = new System.Drawing.Size(264, 24);
            this.menuSetRTParameters.Text = "&Set Real Time Parameter";
            this.menuSetRTParameters.Click += new System.EventHandler(this.menuSetRTParameters_Click);
            // 
            // menuLoadDefaultDrillstring
            // 
            this.menuLoadDefaultDrillstring.Image = ((System.Drawing.Image)(resources.GetObject("menuLoadDefaultDrillstring.Image")));
            this.menuLoadDefaultDrillstring.Name = "menuLoadDefaultDrillstring";
            this.menuLoadDefaultDrillstring.ShortcutKeyDisplayString = "F6";
            this.menuLoadDefaultDrillstring.ShortcutKeys = System.Windows.Forms.Keys.F6;
            this.menuLoadDefaultDrillstring.Size = new System.Drawing.Size(264, 24);
            this.menuLoadDefaultDrillstring.Text = "&Load Default Drillstring";
            this.menuLoadDefaultDrillstring.Click += new System.EventHandler(this.menuLoadDefaultDrillstring_Click);
            // 
            // menuRefreshWell
            // 
            this.menuRefreshWell.Image = ((System.Drawing.Image)(resources.GetObject("menuRefreshWell.Image")));
            this.menuRefreshWell.Name = "menuRefreshWell";
            this.menuRefreshWell.ShortcutKeyDisplayString = "F7";
            this.menuRefreshWell.ShortcutKeys = System.Windows.Forms.Keys.F7;
            this.menuRefreshWell.Size = new System.Drawing.Size(264, 24);
            this.menuRefreshWell.Text = "&Refresh Well List";
            this.menuRefreshWell.Click += new System.EventHandler(this.menuRefreshWell_Click);
            // 
            // menuView
            // 
            this.menuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolBar,
            this.menuStatusBar,
            this.toolStripMenuItem4,
            this.menuConfigPanel,
            this.toolStripMenuItem5,
            this.menuZoomIn,
            this.menuZoomAll,
            this.menuPan});
            this.menuView.Name = "menuView";
            this.menuView.Size = new System.Drawing.Size(53, 24);
            this.menuView.Text = "&View";
            // 
            // menuToolBar
            // 
            this.menuToolBar.Checked = true;
            this.menuToolBar.CheckOnClick = true;
            this.menuToolBar.CheckState = System.Windows.Forms.CheckState.Checked;
            this.menuToolBar.Name = "menuToolBar";
            this.menuToolBar.Size = new System.Drawing.Size(185, 24);
            this.menuToolBar.Text = "&Tool Bar";
            this.menuToolBar.Click += new System.EventHandler(this.menuToolBar_Click);
            // 
            // menuStatusBar
            // 
            this.menuStatusBar.Checked = true;
            this.menuStatusBar.CheckOnClick = true;
            this.menuStatusBar.CheckState = System.Windows.Forms.CheckState.Checked;
            this.menuStatusBar.Name = "menuStatusBar";
            this.menuStatusBar.Size = new System.Drawing.Size(185, 24);
            this.menuStatusBar.Text = "&Status Bar";
            this.menuStatusBar.Click += new System.EventHandler(this.menuStatusBar_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(182, 6);
            // 
            // menuConfigPanel
            // 
            this.menuConfigPanel.Checked = true;
            this.menuConfigPanel.CheckOnClick = true;
            this.menuConfigPanel.CheckState = System.Windows.Forms.CheckState.Checked;
            this.menuConfigPanel.Image = ((System.Drawing.Image)(resources.GetObject("menuConfigPanel.Image")));
            this.menuConfigPanel.Name = "menuConfigPanel";
            this.menuConfigPanel.ShortcutKeyDisplayString = "F9";
            this.menuConfigPanel.ShortcutKeys = System.Windows.Forms.Keys.F9;
            this.menuConfigPanel.Size = new System.Drawing.Size(185, 24);
            this.menuConfigPanel.Text = "&Config Panel";
            this.menuConfigPanel.Click += new System.EventHandler(this.menuConfigPanel_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(182, 6);
            // 
            // menuZoomIn
            // 
            this.menuZoomIn.Image = ((System.Drawing.Image)(resources.GetObject("menuZoomIn.Image")));
            this.menuZoomIn.Name = "menuZoomIn";
            this.menuZoomIn.Size = new System.Drawing.Size(185, 24);
            this.menuZoomIn.Text = "Zoom &In";
            this.menuZoomIn.Click += new System.EventHandler(this.menuZoomIn_Click);
            // 
            // menuZoomAll
            // 
            this.menuZoomAll.Image = ((System.Drawing.Image)(resources.GetObject("menuZoomAll.Image")));
            this.menuZoomAll.Name = "menuZoomAll";
            this.menuZoomAll.Size = new System.Drawing.Size(185, 24);
            this.menuZoomAll.Text = "Zoom &All";
            this.menuZoomAll.Click += new System.EventHandler(this.menuZoomAll_Click);
            // 
            // menuPan
            // 
            this.menuPan.Image = ((System.Drawing.Image)(resources.GetObject("menuPan.Image")));
            this.menuPan.Name = "menuPan";
            this.menuPan.Size = new System.Drawing.Size(185, 24);
            this.menuPan.Text = "&Pan";
            this.menuPan.Click += new System.EventHandler(this.menuPan_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHelp,
            this.toolStripMenuItem6,
            this.menuAbout});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(53, 24);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // menuHelp
            // 
            this.menuHelp.Image = ((System.Drawing.Image)(resources.GetObject("menuHelp.Image")));
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.ShortcutKeyDisplayString = "F1";
            this.menuHelp.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.menuHelp.Size = new System.Drawing.Size(289, 24);
            this.menuHelp.Text = "&Help Topic";
            this.menuHelp.Click += new System.EventHandler(this.menuHelp_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(286, 6);
            // 
            // menuAbout
            // 
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Size = new System.Drawing.Size(289, 24);
            this.menuAbout.Text = "&About Sag Correction(MaxBHA)";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
            // 
            // toolStrip
            // 
            this.toolStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbRun,
            this.tsbRealtime,
            this.tsbReport,
            this.toolStripSeparator1,
            this.tsbZoominMain,
            this.tsbZoomAllMain,
            this.tsbPanMain,
            this.toolStripSeparator2,
            this.tsbServer,
            this.tsbSetRTParameter,
            this.tsbLoadDefaultDrillstring,
            this.tsbRefreshWell,
            this.tsbSurveyParameters,
            this.toolStripSeparator3,
            this.tsbHelp});
            this.toolStrip.Location = new System.Drawing.Point(0, 28);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1016, 27);
            this.toolStrip.TabIndex = 61;
            this.toolStrip.Text = "toolStrip2";
            // 
            // tsbRun
            // 
            this.tsbRun.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbRun.Image = global::Sag_Correction_MaxBHA.Properties.Resources.Run_Button;
            this.tsbRun.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbRun.ImageTransparentColor = System.Drawing.Color.Transparent;
            this.tsbRun.Name = "tsbRun";
            this.tsbRun.Size = new System.Drawing.Size(23, 24);
            this.tsbRun.Text = "toolStripButton1";
            this.tsbRun.ToolTipText = "Run calculation (Ctrl+R)";
            this.tsbRun.Click += new System.EventHandler(this.tsbRun_Click);
            // 
            // tsbRealtime
            // 
            this.tsbRealtime.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbRealtime.Image = ((System.Drawing.Image)(resources.GetObject("tsbRealtime.Image")));
            this.tsbRealtime.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbRealtime.Name = "tsbRealtime";
            this.tsbRealtime.Size = new System.Drawing.Size(24, 24);
            this.tsbRealtime.Text = "toolStripButton2";
            this.tsbRealtime.ToolTipText = "Run real time calculation (Ctrl+T)";
            this.tsbRealtime.Click += new System.EventHandler(this.tsbRealtime_Click);
            // 
            // tsbReport
            // 
            this.tsbReport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbReport.Enabled = false;
            this.tsbReport.Image = ((System.Drawing.Image)(resources.GetObject("tsbReport.Image")));
            this.tsbReport.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbReport.Name = "tsbReport";
            this.tsbReport.Size = new System.Drawing.Size(24, 24);
            this.tsbReport.Text = "toolStripButton3";
            this.tsbReport.ToolTipText = "Create report (Ctrl+P)";
            this.tsbReport.Click += new System.EventHandler(this.tsbReport_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbZoominMain
            // 
            this.tsbZoominMain.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbZoominMain.Image = ((System.Drawing.Image)(resources.GetObject("tsbZoominMain.Image")));
            this.tsbZoominMain.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbZoominMain.Name = "tsbZoominMain";
            this.tsbZoominMain.Size = new System.Drawing.Size(24, 24);
            this.tsbZoominMain.Text = "toolStripButton4";
            this.tsbZoominMain.ToolTipText = "Zoom In";
            this.tsbZoominMain.Click += new System.EventHandler(this.tsbZoominMain_Click);
            // 
            // tsbZoomAllMain
            // 
            this.tsbZoomAllMain.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbZoomAllMain.Image = ((System.Drawing.Image)(resources.GetObject("tsbZoomAllMain.Image")));
            this.tsbZoomAllMain.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbZoomAllMain.Name = "tsbZoomAllMain";
            this.tsbZoomAllMain.Size = new System.Drawing.Size(24, 24);
            this.tsbZoomAllMain.Text = "toolStripButton5";
            this.tsbZoomAllMain.ToolTipText = "Zoom All";
            this.tsbZoomAllMain.Click += new System.EventHandler(this.tsbZoomAllMain_Click);
            // 
            // tsbPanMain
            // 
            this.tsbPanMain.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbPanMain.Image = ((System.Drawing.Image)(resources.GetObject("tsbPanMain.Image")));
            this.tsbPanMain.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbPanMain.Name = "tsbPanMain";
            this.tsbPanMain.Size = new System.Drawing.Size(24, 24);
            this.tsbPanMain.Text = "toolStripButton6";
            this.tsbPanMain.ToolTipText = "Pan";
            this.tsbPanMain.Click += new System.EventHandler(this.tsbPanMain_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbServer
            // 
            this.tsbServer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbServer.Image = ((System.Drawing.Image)(resources.GetObject("tsbServer.Image")));
            this.tsbServer.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbServer.Name = "tsbServer";
            this.tsbServer.Size = new System.Drawing.Size(24, 24);
            this.tsbServer.Text = "toolStripButton7";
            this.tsbServer.ToolTipText = "Select data server (Ctrl+S)";
            this.tsbServer.Click += new System.EventHandler(this.tsbServer_Click);
            // 
            // tsbSetRTParameter
            // 
            this.tsbSetRTParameter.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbSetRTParameter.Image = ((System.Drawing.Image)(resources.GetObject("tsbSetRTParameter.Image")));
            this.tsbSetRTParameter.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSetRTParameter.Name = "tsbSetRTParameter";
            this.tsbSetRTParameter.Size = new System.Drawing.Size(24, 24);
            this.tsbSetRTParameter.Text = "Set Real Time Parameters";
            this.tsbSetRTParameter.ToolTipText = "Set real time parameters (F5)";
            this.tsbSetRTParameter.Click += new System.EventHandler(this.tsbSetRTParameter_Click);
            // 
            // tsbLoadDefaultDrillstring
            // 
            this.tsbLoadDefaultDrillstring.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbLoadDefaultDrillstring.Image = ((System.Drawing.Image)(resources.GetObject("tsbLoadDefaultDrillstring.Image")));
            this.tsbLoadDefaultDrillstring.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbLoadDefaultDrillstring.Name = "tsbLoadDefaultDrillstring";
            this.tsbLoadDefaultDrillstring.Size = new System.Drawing.Size(24, 24);
            this.tsbLoadDefaultDrillstring.Text = "toolStripButton1";
            this.tsbLoadDefaultDrillstring.ToolTipText = "Load default data (F6)";
            this.tsbLoadDefaultDrillstring.Click += new System.EventHandler(this.tsbLoadDefaultDrillstring_Click);
            // 
            // tsbRefreshWell
            // 
            this.tsbRefreshWell.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbRefreshWell.Image = ((System.Drawing.Image)(resources.GetObject("tsbRefreshWell.Image")));
            this.tsbRefreshWell.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbRefreshWell.Name = "tsbRefreshWell";
            this.tsbRefreshWell.Size = new System.Drawing.Size(24, 24);
            this.tsbRefreshWell.Text = "toolStripButton1";
            this.tsbRefreshWell.ToolTipText = "Refresh Well/Run/Description (F7)";
            this.tsbRefreshWell.Click += new System.EventHandler(this.tsbRefreshWell_Click);
            // 
            // tsbSurveyParameters
            // 
            this.tsbSurveyParameters.Checked = true;
            this.tsbSurveyParameters.CheckOnClick = true;
            this.tsbSurveyParameters.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsbSurveyParameters.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbSurveyParameters.Image = ((System.Drawing.Image)(resources.GetObject("tsbSurveyParameters.Image")));
            this.tsbSurveyParameters.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSurveyParameters.Name = "tsbSurveyParameters";
            this.tsbSurveyParameters.Size = new System.Drawing.Size(24, 24);
            this.tsbSurveyParameters.Text = "toolStripButton1";
            this.tsbSurveyParameters.ToolTipText = "Show survey parameter panel (F9)";
            this.tsbSurveyParameters.Click += new System.EventHandler(this.tsbSurveyParameters_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbHelp
            // 
            this.tsbHelp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbHelp.Image = ((System.Drawing.Image)(resources.GetObject("tsbHelp.Image")));
            this.tsbHelp.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbHelp.Name = "tsbHelp";
            this.tsbHelp.Size = new System.Drawing.Size(24, 24);
            this.tsbHelp.Text = "toolStripButton8";
            this.tsbHelp.ToolTipText = "Help";
            this.tsbHelp.Click += new System.EventHandler(this.tsbHelp_Click);
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.BackColor = System.Drawing.Color.Red;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(893, 5);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(118, 18);
            this.label10.TabIndex = 62;
            this.label10.Text = "HALLIBURTON";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLicense
            // 
            this.lblLicense.AutoSize = true;
            this.lblLicense.BackColor = System.Drawing.Color.White;
            this.lblLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLicense.ForeColor = System.Drawing.Color.Red;
            this.lblLicense.Interval = 1000;
            this.lblLicense.Location = new System.Drawing.Point(218, 0);
            this.lblLicense.MinimumSize = new System.Drawing.Size(0, 23);
            this.lblLicense.Name = "lblLicense";
            this.lblLicense.Size = new System.Drawing.Size(210, 23);
            this.lblLicense.TabIndex = 63;
            this.lblLicense.Text = "Your license expires in 14 days!";
            this.lblLicense.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLicense.Visible = false;
            // 
            // SagCorrection
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(6, 15);
            this.ClientSize = new System.Drawing.Size(1016, 734);
            this.Controls.Add(this.lblLicense);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.panelLeftTop);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.geoControl);
            this.Controls.Add(this.lbStatus2);
            this.Controls.Add(this.lbStatus1);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.plSchematic);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.pbProgress);
            this.Controls.Add(this.stbMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(720, 750);
            this.Name = "SagCorrection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sag Correction(MaxBHA)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Closing += new System.ComponentModel.CancelEventHandler(this.SagCorrection_Closing);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SagCorrection_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SagCorrection_FormClosed);
            this.Load += new System.EventHandler(this.SagCorrection_Load);
            this.HelpRequested += new System.Windows.Forms.HelpEventHandler(this.SagCorrection_HelpRequested);
            this.Resize += new System.EventHandler(this.SagCorrection_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.stpProgress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stpOrigModel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stpCalcStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stpServer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stpUnit)).EndInit();
            this.plSchematic.ResumeLayout(false);
            this.gbSchematic.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureCircle)).EndInit();
            this.plChart.ResumeLayout(false);
            this.plConfig.ResumeLayout(false);
            this.plConfig.PerformLayout();
            this.gbTimeLimit.ResumeLayout(false);
            this.gbTimeLimit.PerformLayout();
            this.gbRealtime.ResumeLayout(false);
            this.gbRealtime.PerformLayout();
            this.gbOption.ResumeLayout(false);
            this.gbOption.PerformLayout();
            this.gbGeneral.ResumeLayout(false);
            this.gbGeneral.PerformLayout();
            this.gbGeometry.ResumeLayout(false);
            this.gbGeometry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgHole)).EndInit();
            this.gbDrillstringType.ResumeLayout(false);
            this.plRegulus.ResumeLayout(false);
            this.plRegulus.PerformLayout();
            this.plGeo.ResumeLayout(false);
            this.plGeo.PerformLayout();
            this.plV.ResumeLayout(false);
            this.plV.PerformLayout();
            this.gbSurvey.ResumeLayout(false);
            this.gbSurvey.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.error1)).EndInit();
            this.tabSurveys.ResumeLayout(false);
            this.tabSurvey1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgSurvey1)).EndInit();
            this.tabSurvey2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgSurvey2)).EndInit();
            this.panelLeftTop.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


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

            if (m_icp.IsRegistered)
            {
                m_icp.UnRegister();
            }
        }


        #region window design

        private System.Windows.Forms.ImageList ilToolBar;
        private System.Windows.Forms.StatusBar stbMain;
        private System.Windows.Forms.StatusBarPanel stpProgress;
        private System.Windows.Forms.StatusBarPanel stpOrigModel;
        private System.Windows.Forms.OpenFileDialog openFileDlg;
        private System.Windows.Forms.SaveFileDialog saveFileDlg;
        private System.ComponentModel.IContainer components;

        private Thread calcThread = null;
        public System.Windows.Forms.PrintDialog dlgPrint;
        private System.Drawing.Printing.PrintDocument printDocument;
        public System.Windows.Forms.PrintPreviewDialog dlgPreview;
        public System.Windows.Forms.ProgressBar pbProgress;
        private System.Windows.Forms.StatusBarPanel stpServer;
        private System.Windows.Forms.StatusBarPanel stpUnit;
        private System.Windows.Forms.StatusBarPanel stpCalcStatus;
        private System.Windows.Forms.Panel plSchematic;
        private System.Windows.Forms.GroupBox gbSchematic;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.Panel plChart;
        private System.Windows.Forms.TabControl tabResultChart;
        private System.Windows.Forms.Panel plConfig;
        private FlexGraphControl.SchematicControl bhaConfig;
        private FlexGraphControl.FlexGraph fgResultChart;
        private System.Windows.Forms.GroupBox gbSurvey; 
        private ToolTip toolTip;
        private bool calcInProcess = false; 
        private Label label1;
        private ErrorProvider error1;
        private Label lbStatus1;
        private Label lbStatus2;
        private RadioButton rbDualSurvey;
        private RadioButton rbSingleSurvey;
        private ComboBox cbSvyToolface;
        private ComboBox cbSvyDeflec;
        private ComboBox comboBoxHoleSize;
        private ComboBox tbSvyDeflecRec;
        private CheckBox cbHoleSize;
        private TextBox tbSvyEnd;
        private TextBox tbSvyStart;
        private ComboBox cbSvyOutput1;
        private ComboBox cbSvyInput1;
        private TextBox tbSvyBit1;
        private Label lblEndDepth;
        private Label lblSartDepth;
        private Label lblStoB;
        private Label lblOutput;
        private Label lblInput;
        private ComboBox cbRun;
        private ComboBox cbWell;
        private System.Windows.Forms.ComboBox cbDesc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2; 

        #endregion 
        private GroupBox gbGeometry;
        private C1FlexGrid fgHole;
        private RadioButton rbMultiHole;
        private RadioButton rbSingleHole;
        private TextBox tbSingleHz;
        private TextBox tbMud;
        private Label lbMudWeight;
        private TabControl tabSurveys;
        private TabPage tabSurvey1;
        private C1FlexGrid fgSurvey1;
        private TabPage tabSurvey2;
        private C1FlexGrid fgSurvey2;
        private TextBox tbSvyBit2;
        private ComboBox cbSvyInput2;
        private Label lblStoB2;
        private ComboBox cbSvyOutput2;
        private Label label13;
        private Label label11;
        private GroupBox gbGeneral;
        private GeometryControl.ComponentControl geoControl;
        private Panel panelLeftTop;
        private Splitter splitter2;
        private Button btnExtend;
        private Panel panel2;
        private ImageList imagebutton;
        private GroupBox gbOption;
        private RadioButton rbtnAdvance;
        private RadioButton rbtnStandard;
        private Label lblSingleHoleSize;
        private ErrorProvider errorProvider;
        private PictureBox pictureCircle;
        private Panel panel4;
        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem menuRun;
        private ToolStripMenuItem menuRealtimeRun;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem menuReport;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem menuExit;
        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem menuAbout;
        private ToolStrip toolStrip;
        private ToolStripButton tsbRun;
        private ToolStripButton tsbRealtime;
        private ToolStripButton tsbReport;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton tsbZoominMain;
        private ToolStripButton tsbZoomAllMain;
        private ToolStripButton tsbPanMain;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton tsbServer;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton tsbHelp;
        private GroupBox gbDrillstringType;
        private Panel plMotor;
        private Panel plEZ;
        private Panel plRotary;
        private Panel plGeo;
        private Panel plRegulus;
        private Panel plV;
        private Label lbMPF;
        private TextBox tbMPF;
        private Label lbMPE;
        private TextBox tbMPE;
        private Label lbAPE;
        private TextBox tbAPE;
        private Panel panel3;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbZoomIn;
        private ToolStripButton tsbZoomAll;
        private ToolStripButton tsbPan;
        private ToolStripMenuItem menuServer;
        private ToolStripSeparator toolStripMenuItem3;
        private FlexGraphControl.FlexGraph fgResultChartMemo;
        private ComboBox cbSvySensor1;
        private Label label12;
        private Label lblSensor;
        private ComboBox cbSvySensor2;
        private ComboBox tbSvyToolfaceRec;
        private ToolStripButton tsbSetRTParameter;
        private TextBox tbSvyStart2;
        private Label label5;
        private TextBox tbSvyEnd2;
        private Label label7;
        private Label label10;
        private ToolStripButton tsbLoadDefaultDrillstring;
        private ToolStripButton tsbRefreshWell;
        private ToolStripButton tsbSurveyParameters;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem menuView;
        private ToolStripMenuItem menuSetRTParameters;
        private ToolStripMenuItem menuLoadDefaultDrillstring;
        private ToolStripMenuItem menuRefreshWell;
        private ToolStripMenuItem menuToolBar;
        private ToolStripMenuItem menuStatusBar;
        private ToolStripSeparator toolStripMenuItem4;
        private ToolStripMenuItem menuConfigPanel;
        private ToolStripSeparator toolStripMenuItem5;
        private ToolStripMenuItem menuZoomIn;
        private ToolStripMenuItem menuZoomAll;
        private ToolStripMenuItem menuPan;
        private ToolStripSeparator toolStripMenuItem6;
        private GroupBox groupBox4;
        private GroupBox groupBox1;
        private ToolStripMenuItem menuSave;
        private ToolStripMenuItem menuLoad;
        private ToolStripSeparator toolStripSeparator4;
        private CheckBox ckTimeLimit;
        private TextBox tbTimeLimit;
        private Label label14;
        private BlinkingLabel lblLicense;
        private GroupBox groupBox6;
        private Label label18;
        private Label label19;
        private Label label16;
        private Label label17;
        private TextBox tbxNum;
        private GroupBox gbRealtime;
        private Label label6;
        private GroupBox gbTimeLimit;
        private CheckBox chkReprocessAll;
        private Label lbWarning2;
        private Label lbWarning1;
        private Label label15;
        private CheckBox ckEDL;
        private ComboBox cbSvyTFDesc2;
        private Label label9;
        private ComboBox cbSvyTFDesc1;
        private Label label8;
        private TextBox _tbPadPos;
        private TextBox _tbRssForce;
        private Label label23;
        private TextBox _tbWobLoss;
        private Label label21;
        private TextBox _tbHoleOvg;
        private Label label20;
        private Label label24;
        private ComboBox cbDDEMode;
        private CheckBox chkUseDDE;
        private ComboBox cbBorehole;
    }
}
