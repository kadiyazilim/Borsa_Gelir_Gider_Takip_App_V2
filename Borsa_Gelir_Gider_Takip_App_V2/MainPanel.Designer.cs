namespace Borsa_Gelir_Gider_Takip_App_V2
{
    partial class MainPanel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainPanel));
            lostPanel1 = new ReaLTaiizor.Controls.LostPanel();
            btnAyarlar = new Button();
            btnTemettuAlimleri = new Button();
            btnEtfAlimlari = new Button();
            btnEtfListesi = new Button();
            btnPanel = new Button();
            pnlMainPanel = new ReaLTaiizor.Controls.LostBorderPanel();
            lostPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lostPanel1
            // 
            lostPanel1.BackColor = Color.FromArgb(63, 63, 70);
            lostPanel1.Controls.Add(btnAyarlar);
            lostPanel1.Controls.Add(btnTemettuAlimleri);
            lostPanel1.Controls.Add(btnEtfAlimlari);
            lostPanel1.Controls.Add(btnEtfListesi);
            lostPanel1.Controls.Add(btnPanel);
            lostPanel1.Font = new Font("Segoe UI", 12F);
            lostPanel1.ForeColor = Color.White;
            lostPanel1.Location = new Point(5, 39);
            lostPanel1.Name = "lostPanel1";
            lostPanel1.Padding = new Padding(5);
            lostPanel1.ShowText = true;
            lostPanel1.Size = new Size(223, 859);
            lostPanel1.TabIndex = 0;
            // 
            // btnAyarlar
            // 
            btnAyarlar.FlatStyle = FlatStyle.Flat;
            btnAyarlar.Image = (Image)resources.GetObject("btnAyarlar.Image");
            btnAyarlar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAyarlar.Location = new Point(50, 795);
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Size = new Size(132, 50);
            btnAyarlar.TabIndex = 1;
            btnAyarlar.Text = "      Ayarlar";
            btnAyarlar.UseVisualStyleBackColor = true;
            btnAyarlar.Click += btnAyarlar_Click;
            // 
            // btnTemettuAlimleri
            // 
            btnTemettuAlimleri.Dock = DockStyle.Top;
            btnTemettuAlimleri.FlatStyle = FlatStyle.Flat;
            btnTemettuAlimleri.Image = (Image)resources.GetObject("btnTemettuAlimleri.Image");
            btnTemettuAlimleri.ImageAlign = ContentAlignment.MiddleLeft;
            btnTemettuAlimleri.Location = new Point(0, 162);
            btnTemettuAlimleri.Name = "btnTemettuAlimleri";
            btnTemettuAlimleri.Size = new Size(223, 54);
            btnTemettuAlimleri.TabIndex = 0;
            btnTemettuAlimleri.Text = "        Temettüler";
            btnTemettuAlimleri.TextAlign = ContentAlignment.MiddleLeft;
            btnTemettuAlimleri.UseVisualStyleBackColor = true;
            btnTemettuAlimleri.Click += btnTemettuAlimleri_Click;
            // 
            // btnEtfAlimlari
            // 
            btnEtfAlimlari.Dock = DockStyle.Top;
            btnEtfAlimlari.FlatStyle = FlatStyle.Flat;
            btnEtfAlimlari.Image = (Image)resources.GetObject("btnEtfAlimlari.Image");
            btnEtfAlimlari.ImageAlign = ContentAlignment.MiddleLeft;
            btnEtfAlimlari.Location = new Point(0, 108);
            btnEtfAlimlari.Name = "btnEtfAlimlari";
            btnEtfAlimlari.Size = new Size(223, 54);
            btnEtfAlimlari.TabIndex = 0;
            btnEtfAlimlari.Text = "        ETF / BYF Alımları";
            btnEtfAlimlari.TextAlign = ContentAlignment.MiddleLeft;
            btnEtfAlimlari.UseVisualStyleBackColor = true;
            btnEtfAlimlari.Click += btnEtfAlimlari_Click;
            // 
            // btnEtfListesi
            // 
            btnEtfListesi.Dock = DockStyle.Top;
            btnEtfListesi.FlatStyle = FlatStyle.Flat;
            btnEtfListesi.Image = (Image)resources.GetObject("btnEtfListesi.Image");
            btnEtfListesi.ImageAlign = ContentAlignment.MiddleLeft;
            btnEtfListesi.Location = new Point(0, 54);
            btnEtfListesi.Name = "btnEtfListesi";
            btnEtfListesi.Size = new Size(223, 54);
            btnEtfListesi.TabIndex = 0;
            btnEtfListesi.Text = "        ETF / BYF Listesi\r\n";
            btnEtfListesi.TextAlign = ContentAlignment.MiddleLeft;
            btnEtfListesi.UseVisualStyleBackColor = true;
            btnEtfListesi.Click += btnEtfListesi_Click;
            // 
            // btnPanel
            // 
            btnPanel.Dock = DockStyle.Top;
            btnPanel.FlatStyle = FlatStyle.Flat;
            btnPanel.Image = (Image)resources.GetObject("btnPanel.Image");
            btnPanel.ImageAlign = ContentAlignment.MiddleLeft;
            btnPanel.Location = new Point(0, 0);
            btnPanel.Name = "btnPanel";
            btnPanel.Size = new Size(223, 54);
            btnPanel.TabIndex = 0;
            btnPanel.Text = "        Panel";
            btnPanel.TextAlign = ContentAlignment.MiddleLeft;
            btnPanel.UseVisualStyleBackColor = true;
            btnPanel.Click += btnPanel_Click;
            // 
            // pnlMainPanel
            // 
            pnlMainPanel.BackColor = Color.FromArgb(63, 63, 70);
            pnlMainPanel.BorderColor = Color.DodgerBlue;
            pnlMainPanel.Font = new Font("Segoe UI", 12F);
            pnlMainPanel.ForeColor = Color.White;
            pnlMainPanel.Location = new Point(231, 39);
            pnlMainPanel.Name = "pnlMainPanel";
            pnlMainPanel.Padding = new Padding(5);
            pnlMainPanel.ShowText = true;
            pnlMainPanel.Size = new Size(1167, 859);
            pnlMainPanel.TabIndex = 1;
            // 
            // MainPanel
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(63, 63, 70);
            ClientSize = new Size(1400, 900);
            Controls.Add(pnlMainPanel);
            Controls.Add(lostPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Image = (Image)resources.GetObject("$this.Image");
            MaximizeBox = false;
            Name = "MainPanel";
            Sizable = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Borsa ETF / BYF / Hisse Senedi ve Temettü Takip Uygulaması";
            Load += MainPanel_Load;
            lostPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.LostPanel lostPanel1;
        private Button btnTemettuAlimleri;
        private Button btnEtfAlimlari;
        private Button btnEtfListesi;
        private Button btnPanel;
        private ReaLTaiizor.Controls.LostBorderPanel pnlMainPanel;
        private Button btnAyarlar;
    }
}