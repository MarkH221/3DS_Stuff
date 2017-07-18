namespace DragonBallFusionQRInj
{
    partial class Form1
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
            opnbtn = new System.Windows.Forms.Button();
            status = new System.Windows.Forms.Label();
            cclothes = new System.Windows.Forms.CheckBox();
            ccharacters = new System.Windows.Forms.CheckBox();
            cquest = new System.Windows.Forms.CheckBox();
            label1 = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // opnbtn
            // 
            opnbtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            opnbtn.Location = new System.Drawing.Point(13, 134);
            opnbtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            opnbtn.Name = "opnbtn";
            opnbtn.Size = new System.Drawing.Size(211, 31);
            opnbtn.TabIndex = 0;
            opnbtn.Text = "Do it!";
            opnbtn.UseVisualStyleBackColor = true;
            opnbtn.Click += Opnbtn_Click;
            // 
            // status
            // 
            status.AutoSize = true;
            status.Dock = System.Windows.Forms.DockStyle.Bottom;
            status.Location = new System.Drawing.Point(0, 172);
            status.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            status.Name = "status";
            status.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
            status.Size = new System.Drawing.Size(81, 22);
            status.TabIndex = 1;
            status.Text = "Status: Idle";
            // 
            // cclothes
            // 
            cclothes.AutoSize = true;
            cclothes.Checked = true;
            cclothes.CheckState = System.Windows.Forms.CheckState.Checked;
            cclothes.Location = new System.Drawing.Point(13, 34);
            cclothes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            cclothes.Name = "cclothes";
            cclothes.Size = new System.Drawing.Size(80, 24);
            cclothes.TabIndex = 2;
            cclothes.Text = "Clothes";
            cclothes.UseVisualStyleBackColor = true;
            // 
            // ccharacters
            // 
            ccharacters.AutoSize = true;
            ccharacters.Checked = true;
            ccharacters.CheckState = System.Windows.Forms.CheckState.Checked;
            ccharacters.Location = new System.Drawing.Point(13, 68);
            ccharacters.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            ccharacters.Name = "ccharacters";
            ccharacters.Size = new System.Drawing.Size(100, 24);
            ccharacters.TabIndex = 3;
            ccharacters.Text = "Characters";
            ccharacters.UseVisualStyleBackColor = true;
            // 
            // cquest
            // 
            cquest.AutoSize = true;
            cquest.Checked = true;
            cquest.CheckState = System.Windows.Forms.CheckState.Checked;
            cquest.Location = new System.Drawing.Point(13, 102);
            cquest.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            cquest.Name = "cquest";
            cquest.Size = new System.Drawing.Size(129, 24);
            cquest.TabIndex = 5;
            cquest.Text = "Gohanks Quest";
            cquest.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(12, 9);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(60, 20);
            label1.TabIndex = 6;
            label1.Text = "Unlocks";
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(237, 194);
            Controls.Add(label1);
            Controls.Add(cclothes);
            Controls.Add(cquest);
            Controls.Add(ccharacters);
            Controls.Add(status);
            Controls.Add(opnbtn);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            ShowIcon = false;
            Text = "DB:F QR Unlocks Injector V";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button opnbtn;
        private System.Windows.Forms.Label status;
        private System.Windows.Forms.CheckBox cclothes;
        private System.Windows.Forms.CheckBox ccharacters;
        private System.Windows.Forms.CheckBox cquest;
        private System.Windows.Forms.Label label1;
    }
}

