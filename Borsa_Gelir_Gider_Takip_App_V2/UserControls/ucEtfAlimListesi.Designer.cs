namespace Borsa_Gelir_Gider_Takip_App_V2.UserControls
{
    partial class ucEtfAlimListesi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucEtfAlimListesi));
            lostBorderPanel2 = new ReaLTaiizor.Controls.LostBorderPanel();
            lstEtfList = new MaterialSkin.Controls.MaterialListBox();
            lostSeparator1 = new ReaLTaiizor.Controls.LostSeparator();
            lostLabel1 = new ReaLTaiizor.Controls.LostLabel();
            dungeonListBox1 = new ReaLTaiizor.Controls.DungeonListBox();
            btnSil = new ReaLTaiizor.Controls.Button();
            btnGuncelle = new ReaLTaiizor.Controls.Button();
            btnEkle = new ReaLTaiizor.Controls.Button();
            lostLabel2 = new ReaLTaiizor.Controls.LostLabel();
            lostBorderPanel1 = new ReaLTaiizor.Controls.LostBorderPanel();
            txtAlinanAdet = new ReaLTaiizor.Controls.CrownNumeric();
            dtAlisTarihi = new ReaLTaiizor.Controls.PoisonDateTime();
            cmbByfAdi = new ReaLTaiizor.Controls.CrownComboBox();
            lostSeparator2 = new ReaLTaiizor.Controls.LostSeparator();
            bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            txtKomisyon = new ReaLTaiizor.Controls.DreamTextBox();
            txtToplamFiyat = new ReaLTaiizor.Controls.DreamTextBox();
            txtAdetFiyati = new ReaLTaiizor.Controls.DreamTextBox();
            lostLabel7 = new ReaLTaiizor.Controls.LostLabel();
            lostLabel6 = new ReaLTaiizor.Controls.LostLabel();
            lostLabel5 = new ReaLTaiizor.Controls.LostLabel();
            lostLabel4 = new ReaLTaiizor.Controls.LostLabel();
            lostLabel3 = new ReaLTaiizor.Controls.LostLabel();
            lostBorderPanel3 = new ReaLTaiizor.Controls.LostBorderPanel();
            lstvDetailList = new ListView();
            btnReset = new ReaLTaiizor.Controls.Button();
            lostBorderPanel2.SuspendLayout();
            lostBorderPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAlinanAdet).BeginInit();
            lostBorderPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // lostBorderPanel2
            // 
            lostBorderPanel2.BackColor = Color.FromArgb(63, 63, 70);
            lostBorderPanel2.BorderColor = Color.DodgerBlue;
            lostBorderPanel2.Controls.Add(lstEtfList);
            lostBorderPanel2.Controls.Add(lostSeparator1);
            lostBorderPanel2.Controls.Add(lostLabel1);
            lostBorderPanel2.Dock = DockStyle.Left;
            lostBorderPanel2.Font = new Font("Segoe UI", 12F);
            lostBorderPanel2.ForeColor = Color.White;
            lostBorderPanel2.Location = new Point(0, 0);
            lostBorderPanel2.Name = "lostBorderPanel2";
            lostBorderPanel2.Padding = new Padding(5);
            lostBorderPanel2.ShowText = true;
            lostBorderPanel2.Size = new Size(298, 862);
            lostBorderPanel2.TabIndex = 4;
            // 
            // lstEtfList
            // 
            lstEtfList.BackColor = Color.Black;
            lstEtfList.BorderColor = Color.LightGray;
            lstEtfList.Depth = 0;
            lstEtfList.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            lstEtfList.Location = new Point(3, 71);
            lstEtfList.MouseState = MaterialSkin.MouseState.HOVER;
            lstEtfList.Name = "lstEtfList";
            lstEtfList.SelectedIndex = -1;
            lstEtfList.SelectedItem = null;
            lstEtfList.Size = new Size(290, 788);
            lstEtfList.TabIndex = 2;
            lstEtfList.SelectedIndexChanged += lstEtfList_SelectedIndexChanged;
            // 
            // lostSeparator1
            // 
            lostSeparator1.BackColor = Color.FromArgb(63, 63, 70);
            lostSeparator1.ForeColor = Color.White;
            lostSeparator1.Horizontal = true;
            lostSeparator1.Location = new Point(3, 49);
            lostSeparator1.Name = "lostSeparator1";
            lostSeparator1.Size = new Size(305, 16);
            lostSeparator1.TabIndex = 1;
            lostSeparator1.Text = "lostSeparator1";
            // 
            // lostLabel1
            // 
            lostLabel1.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel1.Font = new Font("Segoe UI", 16F);
            lostLabel1.ForeColor = Color.White;
            lostLabel1.Location = new Point(4, 7);
            lostLabel1.Name = "lostLabel1";
            lostLabel1.Size = new Size(276, 43);
            lostLabel1.TabIndex = 0;
            lostLabel1.Text = "Etf / BYF / Senet Listesi";
            // 
            // dungeonListBox1
            // 
            dungeonListBox1.DrawMode = DrawMode.OwnerDrawFixed;
            dungeonListBox1.Font = new Font("Microsoft Sans Serif", 11F);
            dungeonListBox1.FormattingEnabled = true;
            dungeonListBox1.IntegralHeight = false;
            dungeonListBox1.ItemHeight = 18;
            dungeonListBox1.Location = new Point(333, 107);
            dungeonListBox1.Name = "dungeonListBox1";
            dungeonListBox1.Size = new Size(302, 380);
            dungeonListBox1.TabIndex = 2;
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
            btnSil.Location = new Point(586, 254);
            btnSil.Name = "btnSil";
            btnSil.PressedBorderColor = Color.FromArgb(165, 37, 37);
            btnSil.PressedColor = Color.FromArgb(165, 37, 37);
            btnSil.Size = new Size(104, 50);
            btnSil.TabIndex = 10;
            btnSil.Text = "Sil";
            btnSil.TextAlignment = StringAlignment.Center;
            btnSil.Click += btnSil_Click;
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
            btnGuncelle.Location = new Point(734, 254);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.PressedBorderColor = Color.FromArgb(165, 37, 37);
            btnGuncelle.PressedColor = Color.FromArgb(165, 37, 37);
            btnGuncelle.Size = new Size(104, 50);
            btnGuncelle.TabIndex = 9;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.TextAlignment = StringAlignment.Center;
            btnGuncelle.Click += btnGuncelle_Click;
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
            btnEkle.Location = new Point(734, 254);
            btnEkle.Name = "btnEkle";
            btnEkle.PressedBorderColor = Color.FromArgb(165, 37, 37);
            btnEkle.PressedColor = Color.FromArgb(165, 37, 37);
            btnEkle.Size = new Size(104, 50);
            btnEkle.TabIndex = 8;
            btnEkle.Text = "Ekle";
            btnEkle.TextAlignment = StringAlignment.Center;
            btnEkle.Click += btnEkle_Click;
            // 
            // lostLabel2
            // 
            lostLabel2.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel2.ForeColor = Color.White;
            lostLabel2.Location = new Point(17, 72);
            lostLabel2.Name = "lostLabel2";
            lostLabel2.Size = new Size(244, 29);
            lostLabel2.TabIndex = 2;
            lostLabel2.Text = "ETF / BYF Sembolü";
            // 
            // lostBorderPanel1
            // 
            lostBorderPanel1.BackColor = Color.FromArgb(63, 63, 70);
            lostBorderPanel1.BorderColor = Color.DodgerBlue;
            lostBorderPanel1.Controls.Add(btnReset);
            lostBorderPanel1.Controls.Add(txtAlinanAdet);
            lostBorderPanel1.Controls.Add(dtAlisTarihi);
            lostBorderPanel1.Controls.Add(cmbByfAdi);
            lostBorderPanel1.Controls.Add(lostSeparator2);
            lostBorderPanel1.Controls.Add(bigLabel1);
            lostBorderPanel1.Controls.Add(btnSil);
            lostBorderPanel1.Controls.Add(txtKomisyon);
            lostBorderPanel1.Controls.Add(txtToplamFiyat);
            lostBorderPanel1.Controls.Add(txtAdetFiyati);
            lostBorderPanel1.Controls.Add(lostLabel7);
            lostBorderPanel1.Controls.Add(lostLabel6);
            lostBorderPanel1.Controls.Add(lostLabel5);
            lostBorderPanel1.Controls.Add(lostLabel4);
            lostBorderPanel1.Controls.Add(lostLabel3);
            lostBorderPanel1.Controls.Add(btnGuncelle);
            lostBorderPanel1.Controls.Add(lostLabel2);
            lostBorderPanel1.Controls.Add(btnEkle);
            lostBorderPanel1.Dock = DockStyle.Top;
            lostBorderPanel1.Font = new Font("Segoe UI", 12F);
            lostBorderPanel1.ForeColor = Color.White;
            lostBorderPanel1.Location = new Point(298, 0);
            lostBorderPanel1.Name = "lostBorderPanel1";
            lostBorderPanel1.Padding = new Padding(5);
            lostBorderPanel1.ShowText = true;
            lostBorderPanel1.Size = new Size(875, 324);
            lostBorderPanel1.TabIndex = 5;
            // 
            // txtAlinanAdet
            // 
            txtAlinanAdet.Location = new Point(594, 107);
            txtAlinanAdet.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            txtAlinanAdet.Name = "txtAlinanAdet";
            txtAlinanAdet.Size = new Size(244, 34);
            txtAlinanAdet.TabIndex = 15;
            // 
            // dtAlisTarihi
            // 
            dtAlisTarihi.CustomFormat = "dd.MM.yyyy";
            dtAlisTarihi.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            dtAlisTarihi.FontSize = ReaLTaiizor.Extension.Poison.PoisonDateTimeSize.Medium;
            dtAlisTarihi.Location = new Point(307, 109);
            dtAlisTarihi.MinimumSize = new Size(0, 30);
            dtAlisTarihi.Name = "dtAlisTarihi";
            dtAlisTarihi.Size = new Size(244, 30);
            dtAlisTarihi.TabIndex = 14;
            // 
            // cmbByfAdi
            // 
            cmbByfAdi.DrawMode = DrawMode.OwnerDrawVariable;
            cmbByfAdi.FormattingEnabled = true;
            cmbByfAdi.Location = new Point(17, 106);
            cmbByfAdi.Name = "cmbByfAdi";
            cmbByfAdi.Size = new Size(244, 35);
            cmbByfAdi.TabIndex = 13;
            // 
            // lostSeparator2
            // 
            lostSeparator2.BackColor = Color.FromArgb(63, 63, 70);
            lostSeparator2.ForeColor = Color.White;
            lostSeparator2.Horizontal = true;
            lostSeparator2.Location = new Point(0, 49);
            lostSeparator2.Name = "lostSeparator2";
            lostSeparator2.Size = new Size(862, 16);
            lostSeparator2.TabIndex = 12;
            lostSeparator2.Text = "lostSeparator2";
            // 
            // bigLabel1
            // 
            bigLabel1.AutoSize = true;
            bigLabel1.BackColor = Color.Transparent;
            bigLabel1.Font = new Font("Segoe UI", 20F);
            bigLabel1.ForeColor = Color.Gainsboro;
            bigLabel1.Location = new Point(6, 5);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new Size(709, 46);
            bigLabel1.TabIndex = 11;
            bigLabel1.Text = "ETF / BYF Listele / Ekle / Güncelle / Sil İşlemleri";
            // 
            // txtKomisyon
            // 
            txtKomisyon.BackColor = Color.FromArgb(63, 63, 70);
            txtKomisyon.BorderStyle = BorderStyle.FixedSingle;
            txtKomisyon.ColorA = Color.FromArgb(31, 31, 31);
            txtKomisyon.ColorB = Color.FromArgb(41, 41, 41);
            txtKomisyon.ColorC = Color.FromArgb(51, 51, 51);
            txtKomisyon.ColorD = Color.FromArgb(0, 0, 0, 0);
            txtKomisyon.ColorE = Color.FromArgb(25, 255, 255, 255);
            txtKomisyon.ColorF = Color.Black;
            txtKomisyon.ForeColor = Color.FromArgb(40, 218, 255);
            txtKomisyon.Location = new Point(594, 195);
            txtKomisyon.Name = "txtKomisyon";
            txtKomisyon.Size = new Size(244, 34);
            txtKomisyon.TabIndex = 6;
            txtKomisyon.KeyDown += txtKomisyon_KeyDown;
            txtKomisyon.KeyPress += txtKomisyon_KeyPress;
            // 
            // txtToplamFiyat
            // 
            txtToplamFiyat.BackColor = Color.FromArgb(63, 63, 70);
            txtToplamFiyat.BorderStyle = BorderStyle.FixedSingle;
            txtToplamFiyat.ColorA = Color.FromArgb(31, 31, 31);
            txtToplamFiyat.ColorB = Color.FromArgb(41, 41, 41);
            txtToplamFiyat.ColorC = Color.FromArgb(51, 51, 51);
            txtToplamFiyat.ColorD = Color.FromArgb(0, 0, 0, 0);
            txtToplamFiyat.ColorE = Color.FromArgb(25, 255, 255, 255);
            txtToplamFiyat.ColorF = Color.Black;
            txtToplamFiyat.ForeColor = Color.FromArgb(40, 218, 255);
            txtToplamFiyat.Location = new Point(307, 195);
            txtToplamFiyat.Name = "txtToplamFiyat";
            txtToplamFiyat.Size = new Size(244, 34);
            txtToplamFiyat.TabIndex = 6;
            txtToplamFiyat.KeyDown += txtToplamFiyat_KeyDown;
            txtToplamFiyat.KeyPress += txtToplamFiyat_KeyPress;
            // 
            // txtAdetFiyati
            // 
            txtAdetFiyati.BackColor = Color.FromArgb(63, 63, 70);
            txtAdetFiyati.BorderStyle = BorderStyle.FixedSingle;
            txtAdetFiyati.ColorA = Color.FromArgb(31, 31, 31);
            txtAdetFiyati.ColorB = Color.FromArgb(41, 41, 41);
            txtAdetFiyati.ColorC = Color.FromArgb(51, 51, 51);
            txtAdetFiyati.ColorD = Color.FromArgb(0, 0, 0, 0);
            txtAdetFiyati.ColorE = Color.FromArgb(25, 255, 255, 255);
            txtAdetFiyati.ColorF = Color.Black;
            txtAdetFiyati.ForeColor = Color.FromArgb(40, 218, 255);
            txtAdetFiyati.Location = new Point(17, 195);
            txtAdetFiyati.Name = "txtAdetFiyati";
            txtAdetFiyati.Size = new Size(244, 34);
            txtAdetFiyati.TabIndex = 6;
            txtAdetFiyati.KeyDown += txtAdetFiyati_KeyDown;
            txtAdetFiyati.KeyPress += txtAdetFiyati_KeyPress;
            // 
            // lostLabel7
            // 
            lostLabel7.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel7.ForeColor = Color.White;
            lostLabel7.Location = new Point(594, 160);
            lostLabel7.Name = "lostLabel7";
            lostLabel7.Size = new Size(244, 29);
            lostLabel7.TabIndex = 2;
            lostLabel7.Text = "Komisyon";
            // 
            // lostLabel6
            // 
            lostLabel6.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel6.ForeColor = Color.White;
            lostLabel6.Location = new Point(307, 160);
            lostLabel6.Name = "lostLabel6";
            lostLabel6.Size = new Size(244, 29);
            lostLabel6.TabIndex = 2;
            lostLabel6.Text = "Toplam Tutar";
            // 
            // lostLabel5
            // 
            lostLabel5.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel5.ForeColor = Color.White;
            lostLabel5.Location = new Point(17, 160);
            lostLabel5.Name = "lostLabel5";
            lostLabel5.Size = new Size(244, 29);
            lostLabel5.TabIndex = 2;
            lostLabel5.Text = "Alış Fiyatı";
            // 
            // lostLabel4
            // 
            lostLabel4.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel4.ForeColor = Color.White;
            lostLabel4.Location = new Point(594, 72);
            lostLabel4.Name = "lostLabel4";
            lostLabel4.Size = new Size(244, 29);
            lostLabel4.TabIndex = 2;
            lostLabel4.Text = "Alınan Adet";
            // 
            // lostLabel3
            // 
            lostLabel3.BackColor = Color.FromArgb(63, 63, 70);
            lostLabel3.ForeColor = Color.White;
            lostLabel3.Location = new Point(307, 72);
            lostLabel3.Name = "lostLabel3";
            lostLabel3.Size = new Size(244, 29);
            lostLabel3.TabIndex = 2;
            lostLabel3.Text = "Alındığı Tarih";
            // 
            // lostBorderPanel3
            // 
            lostBorderPanel3.BackColor = Color.FromArgb(63, 63, 70);
            lostBorderPanel3.BorderColor = Color.DodgerBlue;
            lostBorderPanel3.Controls.Add(lstvDetailList);
            lostBorderPanel3.Dock = DockStyle.Fill;
            lostBorderPanel3.Font = new Font("Segoe UI", 12F);
            lostBorderPanel3.ForeColor = Color.White;
            lostBorderPanel3.Location = new Point(298, 324);
            lostBorderPanel3.Name = "lostBorderPanel3";
            lostBorderPanel3.Padding = new Padding(5);
            lostBorderPanel3.ShowText = true;
            lostBorderPanel3.Size = new Size(875, 538);
            lostBorderPanel3.TabIndex = 6;
            lostBorderPanel3.Text = "lostBorderPanel3";
            // 
            // lstvDetailList
            // 
            lstvDetailList.BackColor = Color.FromArgb(63, 63, 70);
            lstvDetailList.BorderStyle = BorderStyle.FixedSingle;
            lstvDetailList.Dock = DockStyle.Fill;
            lstvDetailList.ForeColor = Color.Gainsboro;
            lstvDetailList.Location = new Point(0, 0);
            lstvDetailList.Name = "lstvDetailList";
            lstvDetailList.Size = new Size(875, 538);
            lstvDetailList.TabIndex = 0;
            lstvDetailList.UseCompatibleStateImageBehavior = false;
            lstvDetailList.SelectedIndexChanged += lstvDetailList_SelectedIndexChanged;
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
            btnReset.Location = new Point(17, 254);
            btnReset.Name = "btnReset";
            btnReset.PressedBorderColor = Color.FromArgb(165, 37, 37);
            btnReset.PressedColor = Color.FromArgb(165, 37, 37);
            btnReset.Size = new Size(50, 50);
            btnReset.TabIndex = 16;
            btnReset.TextAlignment = StringAlignment.Center;
            btnReset.Click += btnReset_Click;
            // 
            // ucEtfAlimListesi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lostBorderPanel3);
            Controls.Add(lostBorderPanel1);
            Controls.Add(lostBorderPanel2);
            Name = "ucEtfAlimListesi";
            Size = new Size(1173, 862);
            lostBorderPanel2.ResumeLayout(false);
            lostBorderPanel1.ResumeLayout(false);
            lostBorderPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtAlinanAdet).EndInit();
            lostBorderPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.LostBorderPanel lostBorderPanel2;
        private ReaLTaiizor.Controls.Button btnSil;
        private ReaLTaiizor.Controls.Button btnGuncelle;
        private ReaLTaiizor.Controls.Button btnEkle;
        private ReaLTaiizor.Controls.LostLabel lostLabel2;
        private ReaLTaiizor.Controls.LostSeparator lostSeparator1;
        private ReaLTaiizor.Controls.LostLabel lostLabel1;
        private ReaLTaiizor.Controls.LostBorderPanel lostBorderPanel1;
        private ReaLTaiizor.Controls.DungeonListBox dungeonListBox1;
        private ReaLTaiizor.Controls.LostBorderPanel lostBorderPanel3;
        private ListView lstvDetailList;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private ReaLTaiizor.Controls.LostSeparator lostSeparator2;
        private ReaLTaiizor.Controls.DreamTextBox txtKomisyon;
        private ReaLTaiizor.Controls.DreamTextBox txtToplamFiyat;
        private ReaLTaiizor.Controls.DreamTextBox txtAdetFiyati;
        private ReaLTaiizor.Controls.DreamTextBox txt;
        private ReaLTaiizor.Controls.DreamTextBox dreamTextBox1;
        private ReaLTaiizor.Controls.LostLabel lostLabel7;
        private ReaLTaiizor.Controls.LostLabel lostLabel6;
        private ReaLTaiizor.Controls.LostLabel lostLabel5;
        private ReaLTaiizor.Controls.LostLabel lostLabel4;
        private ReaLTaiizor.Controls.LostLabel lostLabel3;
        private ReaLTaiizor.Controls.CrownComboBox cmbByfAdi;
        private ReaLTaiizor.Controls.PoisonDateTime dtAlisTarihi;
        private ReaLTaiizor.Controls.CrownNumeric txtAlinanAdet;
        private MaterialSkin.Controls.MaterialListBox lstEtfList;
        private ReaLTaiizor.Controls.Button btnReset;
    }
}
