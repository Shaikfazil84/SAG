namespace Sag_Correction_MaxBHA
{

    public delegate void SetDeflectionData(int surveynumber, int index, double value);

    partial class DeflectionDataUtility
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeflectionDataUtility));
            this.lblPrompt = new System.Windows.Forms.Label();
            this.rbPrev = new System.Windows.Forms.RadioButton();
            this.rbDefl = new System.Windows.Forms.RadioButton();
            this.rbZero = new System.Windows.Forms.RadioButton();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tbxPrev = new System.Windows.Forms.TextBox();
            this.tbxDefl = new System.Windows.Forms.TextBox();
            this.btnAll = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblPrompt
            // 
            this.lblPrompt.AutoSize = true;
            this.lblPrompt.Location = new System.Drawing.Point(12, 9);
            this.lblPrompt.Name = "lblPrompt";
            this.lblPrompt.Size = new System.Drawing.Size(251, 26);
            this.lblPrompt.TabIndex = 0;
            this.lblPrompt.Text = "Survey depth (Depth) is missing GP Deflection data.\r\nPlease choose one of the fol" +
                "lowing options:\r\n";
            // 
            // rbPrev
            // 
            this.rbPrev.AutoSize = true;
            this.rbPrev.Location = new System.Drawing.Point(15, 58);
            this.rbPrev.Name = "rbPrev";
            this.rbPrev.Size = new System.Drawing.Size(186, 17);
            this.rbPrev.TabIndex = 1;
            this.rbPrev.TabStop = true;
            this.rbPrev.Text = "Use previous deflection at (Depth)";
            this.rbPrev.UseVisualStyleBackColor = true;
            // 
            // rbDefl
            // 
            this.rbDefl.AutoSize = true;
            this.rbDefl.Location = new System.Drawing.Point(15, 86);
            this.rbDefl.Name = "rbDefl";
            this.rbDefl.Size = new System.Drawing.Size(181, 17);
            this.rbDefl.TabIndex = 2;
            this.rbDefl.TabStop = true;
            this.rbDefl.Text = "Enter deflection value to be used";
            this.rbDefl.UseVisualStyleBackColor = true;
            // 
            // rbZero
            // 
            this.rbZero.AutoSize = true;
            this.rbZero.Location = new System.Drawing.Point(15, 114);
            this.rbZero.Name = "rbZero";
            this.rbZero.Size = new System.Drawing.Size(116, 17);
            this.rbZero.TabIndex = 3;
            this.rbZero.TabStop = true;
            this.rbZero.Text = "Use zero deflection";
            this.rbZero.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(12, 162);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(88, 21);
            this.btnOK.TabIndex = 4;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(200, 162);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 21);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // tbxPrev
            // 
            this.tbxPrev.Location = new System.Drawing.Point(227, 57);
            this.tbxPrev.Name = "tbxPrev";
            this.tbxPrev.ReadOnly = true;
            this.tbxPrev.Size = new System.Drawing.Size(55, 20);
            this.tbxPrev.TabIndex = 6;
            // 
            // tbxDefl
            // 
            this.tbxDefl.Location = new System.Drawing.Point(227, 85);
            this.tbxDefl.Name = "tbxDefl";
            this.tbxDefl.Size = new System.Drawing.Size(55, 20);
            this.tbxDefl.TabIndex = 7;
            // 
            // btnAll
            // 
            this.btnAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAll.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAll.Location = new System.Drawing.Point(106, 162);
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(88, 21);
            this.btnAll.TabIndex = 8;
            this.btnAll.Text = "Apply to All";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            // 
            // DeflectionDataUtility
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(313, 195);
            this.Controls.Add(this.btnAll);
            this.Controls.Add(this.tbxDefl);
            this.Controls.Add(this.tbxPrev);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.rbZero);
            this.Controls.Add(this.rbDefl);
            this.Controls.Add(this.rbPrev);
            this.Controls.Add(this.lblPrompt);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(300, 500);
            this.Name = "DeflectionDataUtility";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Missing Deflection Data";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPrompt;
        private System.Windows.Forms.RadioButton rbPrev;
        private System.Windows.Forms.RadioButton rbDefl;
        private System.Windows.Forms.RadioButton rbZero;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox tbxPrev;
        private System.Windows.Forms.TextBox tbxDefl;
        private System.Windows.Forms.Button btnAll;

    }
}