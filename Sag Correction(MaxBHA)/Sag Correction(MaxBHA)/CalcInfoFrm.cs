using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sag_Correction_MaxBHA
{
	/// <summary>
	/// Summary description for CalcInfoFrm.
	/// </summary>
	public class CalcInfoFrm : System.Windows.Forms.Form
	{
		private C1.Win.C1FlexGrid.C1FlexGrid fgInfo;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public CalcInfoFrm()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CalcInfoFrm));
            this.fgInfo = new C1.Win.C1FlexGrid.C1FlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.fgInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // fgInfo
            // 
            this.fgInfo.ColumnInfo = "3,1,0,0,0,85,Columns:0{Width:1;}\t1{Width:142;}\t2{Width:69;Style:\"TextAlign:RightC" +
                "enter;\";}\t";
            this.fgInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgInfo.Location = new System.Drawing.Point(0, 0);
            this.fgInfo.Name = "fgInfo";
            this.fgInfo.Rows.Count = 1;
            this.fgInfo.Rows.DefaultSize = 17;
            this.fgInfo.Size = new System.Drawing.Size(234, 176);
            this.fgInfo.StyleInfo = resources.GetString("fgInfo.StyleInfo");
            this.fgInfo.TabIndex = 0;
            // 
            // CalcInfoFrm
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.ClientSize = new System.Drawing.Size(234, 176);
            this.Controls.Add(this.fgInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "CalcInfoFrm";
            this.ShowInTaskbar = false;
            this.Text = "Calculation Information";
            this.TopMost = true;
            this.Closed += new System.EventHandler(this.CalcInfoFrm_Closed);
            ((System.ComponentModel.ISupportInitialize)(this.fgInfo)).EndInit();
            this.ResumeLayout(false);

		}
		#endregion

		public string Label1 { set { fgInfo.Cols[1].Caption = value; } }
		public string Label2 { set { fgInfo.Cols[2].Caption = value; } }

		public void Clear()
		{
			fgInfo.Rows.Count = 1;
		}

		public void AddInfo(string description, string val)
		{
			int row = fgInfo.Rows.Count;
			fgInfo.Rows.Add();
			fgInfo[row,1] = description;
			fgInfo[row,2] = val;
		}

		private void CalcInfoFrm_Closed(object sender, System.EventArgs e)
		{
            SagCorrection mainWnd = (SagCorrection)Owner;
			mainWnd.CloseCalcInfoWnd();
		}
	}
}
