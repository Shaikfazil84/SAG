namespace Sag_Correction_MaxBHA
{

    public delegate void SetData(double max, double min, bool ifDefault);

    partial class DlgYAxisRescale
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DlgYAxisRescale));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.DefaultY = new System.Windows.Forms.RadioButton();
            this.UserSetup = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Y-Max";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Y-Min";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(83, 58);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(51, 20);
            this.textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(83, 91);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(51, 20);
            this.textBox2.TabIndex = 3;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(167, 58);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new System.Drawing.Size(51, 20);
            this.textBox3.TabIndex = 4;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(167, 91);
            this.textBox4.Name = "textBox4";
            this.textBox4.ReadOnly = true;
            this.textBox4.Size = new System.Drawing.Size(51, 20);
            this.textBox4.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(64, 143);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(122, 29);
            this.button1.TabIndex = 7;
            this.button1.Text = "Reset Y-Scale";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.DefaultY);
            this.panel1.Controls.Add(this.UserSetup);
            this.panel1.Location = new System.Drawing.Point(64, 15);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(182, 33);
            this.panel1.TabIndex = 8;
            // 
            // DefaultY
            // 
            this.DefaultY.AutoSize = true;
            this.DefaultY.Location = new System.Drawing.Point(93, 10);
            this.DefaultY.Name = "DefaultY";
            this.DefaultY.Size = new System.Drawing.Size(81, 17);
            this.DefaultY.TabIndex = 1;
            this.DefaultY.Text = "Use Default";
            this.DefaultY.UseVisualStyleBackColor = true;
            this.DefaultY.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // UserSetup
            // 
            this.UserSetup.AutoSize = true;
            this.UserSetup.Checked = true;
            this.UserSetup.Location = new System.Drawing.Point(3, 10);
            this.UserSetup.Name = "UserSetup";
            this.UserSetup.Size = new System.Drawing.Size(78, 17);
            this.UserSetup.TabIndex = 0;
            this.UserSetup.TabStop = true;
            this.UserSetup.Text = "User Setup";
            this.UserSetup.UseVisualStyleBackColor = true;
            this.UserSetup.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // DlgYAxisRescale
            // 
            this.AcceptButton = this.button1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(250, 211);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "DlgYAxisRescale";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "YAxisRescale";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Button button1;


        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton DefaultY;
        private System.Windows.Forms.RadioButton UserSetup;


        #region parameters

        public double defaultYMax;
        public double defaultYMin;
        

        #endregion

    }
}