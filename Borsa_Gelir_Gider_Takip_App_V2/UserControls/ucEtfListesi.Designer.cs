namespace Borsa_Gelir_Gider_Takip_App_V2.UserControls
{
    partial class ucEtfListesi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucEtfListesi));
            lstEtfListesi = new ListView();
            lostBorderPanel2 = new ReaLTaiizor.Controls.LostBorderPanel();
            btnReset = new ReaLTaiizor.Controls.Button();
            txtHedef = new ReaLTaiizor.Controls.CrownNumeric();
            btnSil = new ReaLTaiizor.Controls.Button();
            txtEtfAdi = new ReaLTaiizor.Controls.DreamTextBox();
            btnGuncelle = new ReaLTaiizor.Controls.Button();
            txtEtfSembol = new ReaLTaiizor.Controls.DreamTextBox();
            lostLabel4 = new ReaLTaiizor.Controls.LostLabel();
            btnEkle = new ReaLTaiizor.Controls.Button();
            lostLabel3 = new ReaLTaiizor.Controls.LostLabel();
            lostLabel2 = new ReaLTaiizor.Controls.LostLabel();
            lostSeparator1 = new ReaLTaiizor.Controls.LostSeparator();
            lostLabel1 = new ReaLTaiizor.Controls.LostLabel();
            bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            lostBorderPanel3 = new ReaLTaiizor.Controls.LostBorderPanel();
            lostBorderPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtHedef).BeginInit();
            lostBorderPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // lstEtfListesi
            // 
            lstEtfListesi.BackColor = Color.FromArgb(63, 63, 70);
            lstEtfListesi.BorderStyle = BorderStyle.FixedSingle;
            lstEtfListesi.ForeColor = Color.Gainsboro;
            lstEtfListesi.Location = new Point(278, 58);
            lstEtfListesi.MultiSelect = false;
            lstEtfListesi.Name = "lstEtfListesi";
            lstEtfListesi.Size = new Size(895, 804);
            lstEtfListesi.TabIndex = 5;
            lstEtfListesi.UseCompatibleStateImageBehavior = false;
            lstEtfListesi.SelectedIndexChanged += lstEtfListesi_SelectedIndexChanged;
            // 
            // lostBorderPanel2
            // 
            lostBorderPanel2.BackColor = Color.FromArgb(63, 63, 70);
            lostBorderPanel2.BorderColor = Color.DodgerBlue;
            lostBorderPanel2.Controls.Add(btnReset);
            lostBorderPanel2.Controls.Add(txtHedef);
            lostBorderPanel2.Controls.Add(btnSil);
            lostBorderPanel2.Controls.Add(txtEtfAdi);
            lostBorderPanel2.Controls.Add(btnGuncelle);
            lostBorderPanel2.Controls.Add(txtEtfSembol);
            lostBorderPanel2.Controls.Add(lostLabel4);
            lostBorderPanel2.Controls.Add(btnEkle);
            lostBorderPanel2.Controls.Add(lostLabel3);
            lostBorderPanel2.Controls.Add(lostLabel2);
            lostBorderPanel2.Controls.Add(lostSeparator1);
            lostBorderPanel2.Controls.Add(lostLabel1);
            lostBorderPanel2.Dock = DockStyle.Left;
            lostBorderPanel2.Font = new Font("Segoe UI", 12F);
            lostBorderPanel2.ForeColor = Color.White;
            lostBorderPanel2.Location = new Point(0, 0);
            lostBorderPanel2.Name = "lostBorderPanel2";
            lostBorderPanel2.Padding = new Padding(5);
            lostBorderPanel2.ShowText = true;
            lostBorderPanel2.Size = new Size(278, 862);
            lostBorderPanel2.TabIndex = 3;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.Transparent;
            btnReset.BorderColor = Color.FromArgb(0, 0, 192);
            btnReset.EnteredBorderColor = Color.FromArgb(165, 37, 37);
            btnReset.EnteredColor = Color.FromArgb(32, 34, 37);
            btnReset.Font = new Font("Microsoft Sans Serif", 12F);
            btnReset.Image = (Image)resources.GetObject("btnReset.Image");
            btnReset.ImageAlign = ContentAlignment.MiddleCenter;
            btnReset.InactiveColor = Color.FromArgb(32, 34, 37);
            btnReset.Location = new Point(212, 483);
            btnReset.Name = "btnReset";
            btnReset.PressedBorderColor = Color.FromArgb(165, 37, 37);
            btnReset.PressedColor = Color.FromArgb(165, 37, 37);
            btnReset.Size = new Size(50, 50);
            btnReset.TabIndex = 11;
            btnReset.TextAlignment = StringAlignment.Center;
            btnReset.Click += btnReset_Click;
            // 
            // txtHedef
            // 
            txtHedef.Location = new Point(18, 374);
            txtHedef.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            txtHedef.Name = "txtHedef";
            txtHedef.Size = new Size(244, 34);
            txtHedef.TabIndex = 8;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Transparent;
            btnSil.BorderColor = Color.FromArgb(192, 0, 0);
            btnSil.EnteredBorderColor = Color.FromArgb(165, 37, 37);
            btnSil.EnteredColor = Color.FromArgb(32, 34, 37);
            btnSil.Font = new Font("Microsoft Sans Serif", 12F);
            btnSil.Image = null;
            btnSil.ImageAlign = ContentAlignment.MiddleLeft;
            btnSil.InactiveColor = Color.FromArgb(32, 34, 37);
            btnSil.Location = new Point(18, 427);
            btnSil.Name = "btnSil";
            btnSil.PressedBorderColor = Color.FromArgb(165, 37, 37);
            btnSil.PressedColor = Color.FromArgb(165, 37, 37);
            btnSil.Size = new Size(104, 50);
            btnSil.TabIndex = 10;
            btnSil.Text = "Sil";
            btnSil.TextAlignment = StringAlignment.Center;
            btnSil.Click += btnSil_Click;
            // 
            // txtEtfAdi
            // 
            txtEtfAdi.BackColor = Color.FromArgb(63, 63, 70);
            txtEtfAdi.BorderStyle = BorderStyle.FixedSingle;
            txtEtfAdi.ColorA = Color.FromArgb(31, 31, 31);
            txtEtfAdi.ColorB = Color.FromArgb(41, 41, 41);
            txtEtfAdi.ColorC = Color.FromArgb(51, 51, 51);
            txtEtfAdi.ColorD = Color.FromArgb(0, 0, 0, 0);
            txtEtfAdi.ColorE = Color.FromArgb(25, 255, 255, 255);
            txtEtfAdi.ColorF = Color.Black;
            txtEtfAdi.ForeColor = Color.FromArgb(40, 218, 255);
            txtEtfAdi.Location = new Point(18, 211);
            txtEtfAdi.Multiline = true;
            txtEtfAdi.Name = "txtEtfAdi";
            txtEtfAdi.Size = new Size(244, 111);
            txtEtfAdi.TabIndex = 7;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.Transparent;
            btnGuncelle.BorderColor = Color.FromArgb(0, 192, 192);
            btnGuncelle.EnteredBorderColor = Color.FromArgb(165, 37, 37);
            btnGuncelle.EnteredColor = Color.FromArgb(32, 34, 37);
            btnGuncelle.Font = new Font("Microsoft Sans Serif", 12F);
            btnGuncelle.Image = null;
            btnGuncelle.ImageAlign = ContentAlignment.MiddleLeft;
            btnGuncelle.InactiveColor = Color.FromArgb(32, 34, 37);
            btnGuncelle.Location = new Point(158, 427);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.PressedBorderColor = Color.FromArgb(165, 37, 37);
            btnGuncelle.PressedColor = Color.FromArgb(165, 37, 37);
            btnGuncelle.Size = new Size(104, 50);
            btnGuncelle.TabIndex = 9;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.TextAlignment = StringAlignment.Center;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // txtEtfSembol
            // 
            txtEtfSembol.BackColor = Color.FromArgb(63, 63, 70);
            txtEtfSembol.BorderStyle = BorderStyle.FixedSingle;
            txtEtfSembol.ColorA = Color.FromArgb(31, 31, 31);
            txtEtfSembol.ColorB = Color.FromArgb(41, 41, 41);
            txtEtfSembol.ColorC = Color.FromArgb(51, 51, 51);
            txtEtfSembol.ColorD = Color.FromArgb(0, 0, 0, 0);
            txtEtfSembol.ColorE = Color.FromArgb(25, 255, 255, 255);
            txtEtfSembol.ColorF = Color.Black;
            txtEtfSembol.ForeColor = Color.FromArgb(40, 218, 255);
            txtEtfSembol.Location = new Point(18, 117);
            txtEtfSembol.Name = "txtEtfSembol";
            txtEtfSembol.Size = new Size(244, 34);
            txtEtfSembol.TabIndex = 6;
            // 
            // lostLabel4
            // 
            lostLabel4.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel4.ForeColor = Color.White;
            lostLabel4.Location = new Point(18, 339);
            lostLabel4.Name = "lostLabel4";
            lostLabel4.Size = new Size(244, 29);
            lostLabel4.TabIndex = 3;
            lostLabel4.Text = "Hedef Adet";
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.Transparent;
            btnEkle.BorderColor = Color.FromArgb(0, 192, 0);
            btnEkle.EnteredBorderColor = Color.FromArgb(165, 37, 37);
            btnEkle.EnteredColor = Color.FromArgb(32, 34, 37);
            btnEkle.Font = new Font("Microsoft Sans Serif", 12F);
            btnEkle.Image = null;
            btnEkle.ImageAlign = ContentAlignment.MiddleLeft;
            btnEkle.InactiveColor = Color.FromArgb(32, 34, 37);
            btnEkle.Location = new Point(158, 427);
            btnEkle.Name = "btnEkle";
            btnEkle.PressedBorderColor = Color.FromArgb(165, 37, 37);
            btnEkle.PressedColor = Color.FromArgb(165, 37, 37);
            btnEkle.Size = new Size(104, 50);
            btnEkle.TabIndex = 8;
            btnEkle.Text = "Ekle";
            btnEkle.TextAlignment = StringAlignment.Center;
            btnEkle.Click += btnEkle_Click;
            // 
            // lostLabel3
            // 
            lostLabel3.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel3.ForeColor = Color.White;
            lostLabel3.Location = new Point(18, 176);
            lostLabel3.Name = "lostLabel3";
            lostLabel3.Size = new Size(244, 29);
            lostLabel3.TabIndex = 3;
            lostLabel3.Text = "ETF / BYF Adı";
            // 
            // lostLabel2
            // 
            lostLabel2.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel2.ForeColor = Color.White;
            lostLabel2.Location = new Point(18, 82);
            lostLabel2.Name = "lostLabel2";
            lostLabel2.Size = new Size(244, 29);
            lostLabel2.TabIndex = 2;
            lostLabel2.Text = "ETF / BYF Sembolü";
            // 
            // lostSeparator1
            // 
            lostSeparator1.BackColor = Color.FromArgb(63, 63, 70);
            lostSeparator1.ForeColor = Color.White;
            lostSeparator1.Horizontal = true;
            lostSeparator1.Location = new Point(3, 49);
            lostSeparator1.Name = "lostSeparator1";
            lostSeparator1.Size = new Size(272, 16);
            lostSeparator1.TabIndex = 1;
            lostSeparator1.Text = "lostSeparator1";
            // 
            // lostLabel1
            // 
            lostLabel1.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel1.Font = new Font("Segoe UI", 16F);
            lostLabel1.ForeColor = Color.White;
            lostLabel1.Location = new Point(42, 7);
            lostLabel1.Name = "lostLabel1";
            lostLabel1.Size = new Size(194, 43);
            lostLabel1.TabIndex = 0;
            lostLabel1.Text = "Yapılacak İşlem";
            // 
            // bigLabel1
            // 
            bigLabel1.AutoSize = true;
            bigLabel1.BackColor = Color.Transparent;
            bigLabel1.Font = new Font("Segoe UI", 20F);
            bigLabel1.ForeColor = Color.Gainsboro;
            bigLabel1.Location = new Point(4, 6);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new Size(709, 46);
            bigLabel1.TabIndex = 0;
            bigLabel1.Text = "ETF / BYF Listele / Ekle / Güncelle / Sil İşlemleri";
            // 
            // lostBorderPanel3
            // 
            lostBorderPanel3.BackColor = Color.FromArgb(63, 63, 70);
            lostBorderPanel3.BorderColor = Color.DodgerBlue;
            lostBorderPanel3.Controls.Add(bigLabel1);
            lostBorderPanel3.Font = new Font("Segoe UI", 12F);
            lostBorderPanel3.ForeColor = Color.White;
            lostBorderPanel3.Location = new Point(278, 0);
            lostBorderPanel3.Name = "lostBorderPanel3";
            lostBorderPanel3.Padding = new Padding(5);
            lostBorderPanel3.ShowText = true;
            lostBorderPanel3.Size = new Size(895, 58);
            lostBorderPanel3.TabIndex = 4;
            // 
            // ucEtfListesi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lstEtfListesi);
            Controls.Add(lostBorderPanel2);
            Controls.Add(lostBorderPanel3);
            Name = "ucEtfListesi";
            Size = new Size(1173, 862);
            lostBorderPanel2.ResumeLayout(false);
            lostBorderPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtHedef).EndInit();
            lostBorderPanel3.ResumeLayout(false);
            lostBorderPanel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ListView lstEtfListesi;
        private ReaLTaiizor.Controls.LostBorderPanel lostBorderPanel2;
        private ReaLTaiizor.Controls.CrownNumeric txtHedef;
        private ReaLTaiizor.Controls.Button btnSil;
        private ReaLTaiizor.Controls.DreamTextBox txtEtfAdi;
        private ReaLTaiizor.Controls.Button btnGuncelle;
        private ReaLTaiizor.Controls.DreamTextBox txtEtfSembol;
        private ReaLTaiizor.Controls.LostLabel lostLabel4;
        private ReaLTaiizor.Controls.Button btnEkle;
        private ReaLTaiizor.Controls.LostLabel lostLabel3;
        private ReaLTaiizor.Controls.LostLabel lostLabel2;
        private ReaLTaiizor.Controls.LostSeparator lostSeparator1;
        private ReaLTaiizor.Controls.LostLabel lostLabel1;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private ReaLTaiizor.Controls.LostBorderPanel lostBorderPanel3;
        private ReaLTaiizor.Controls.Button btnReset;
    }
}
