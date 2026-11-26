using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

using Microsoft.Win32;

namespace Sag_Correction_MaxBHA
{
	/// <summary>
	/// Summary description for DlgAbout.
	/// </summary>
	public class DlgAbout : System.Windows.Forms.Form
	{
		private System.Windows.Forms.Button btOK;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label lbVersion;
		private System.Windows.Forms.Label lbReleaseDate;
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;

		private const string INSITE_VERSION = "SOFTWARE\\IDAS\\InstallVersions\\Sperry-Sun INSITE";

		public DlgAbout()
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DlgAbout));
            this.btOK = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbVersion = new System.Windows.Forms.Label();
            this.lbReleaseDate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btOK
            // 
            this.btOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btOK.Location = new System.Drawing.Point(171, 173);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(75, 23);
            this.btOK.TabIndex = 0;
            this.btOK.Text = "OK";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Bauhaus 93", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(62, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(343, 32);
            this.label2.TabIndex = 2;
            this.label2.Text = "Sag Correction (MaxBHA)";
            // 
            // label1
            // 
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Image = ((System.Drawing.Image)(resources.GetObject("label1.Image")));
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 38);
            this.label1.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(113, 74);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(176, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "(c) 2000- 2006, All rights reserved";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(113, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(176, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = " Halliburton Energy Services, Inc";
            // 
            // lbVersion
            // 
            this.lbVersion.Location = new System.Drawing.Point(121, 130);
            this.lbVersion.Name = "lbVersion";
            this.lbVersion.Size = new System.Drawing.Size(136, 16);
            this.lbVersion.TabIndex = 6;
            this.lbVersion.Text = "Version: 1.0";
            // 
            // lbReleaseDate
            // 
            this.lbReleaseDate.Location = new System.Drawing.Point(121, 146);
            this.lbReleaseDate.Name = "lbReleaseDate";
            this.lbReleaseDate.Size = new System.Drawing.Size(192, 23);
            this.lbReleaseDate.TabIndex = 7;
            this.lbReleaseDate.Text = "Build: 03/22/2006";
            // 
            // DlgAbout
            // 
            this.AcceptButton = this.btOK;
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.ClientSize = new System.Drawing.Size(419, 208);
            this.Controls.Add(this.lbReleaseDate);
            this.Controls.Add(this.lbVersion);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btOK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DlgAbout";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "About MaxBHA";
            this.Load += new System.EventHandler(this.DlgAbout_Load);
            this.ResumeLayout(false);

		}
		#endregion

		private void DlgAbout_Load(object sender, System.EventArgs e)
		{
			try
			{
				RegistryKey	rk = Registry.LocalMachine.OpenSubKey(INSITE_VERSION);
				string version = (string)rk.GetValue("Release_Version");
				lbVersion.Text = "Version: " + version;

				string date = (string)rk.GetValue("Release_Build");
				lbReleaseDate.Text = "Release Build: " + date;
			}
			catch
			{
			}
	
		}
	}
}
