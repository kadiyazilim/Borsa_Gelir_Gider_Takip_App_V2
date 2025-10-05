namespace Borsa_Gelir_Gider_Takip_App_V2.UserControls
{
    partial class ucAyar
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
            lostBorderPanel1 = new ReaLTaiizor.Controls.LostBorderPanel();
            SuspendLayout();
            // 
            // lostBorderPanel1
            // 
            lostBorderPanel1.BackColor = Color.FromArgb(63, 63, 70);
            lostBorderPanel1.BorderColor = Color.DodgerBlue;
            lostBorderPanel1.Dock = DockStyle.Fill;
            lostBorderPanel1.Font = new Font("Segoe UI", 12F);
            lostBorderPanel1.ForeColor = Color.White;
            lostBorderPanel1.Location = new Point(0, 0);
            lostBorderPanel1.Name = "lostBorderPanel1";
            lostBorderPanel1.Padding = new Padding(5);
            lostBorderPanel1.ShowText = true;
            lostBorderPanel1.Size = new Size(1167, 859);
            lostBorderPanel1.TabIndex = 0;
            // 
            // ucAyar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lostBorderPanel1);
            Name = "ucAyar";
            Size = new Size(1167, 859);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.LostBorderPanel lostBorderPanel1;
    }
}
