using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context;
using Borsa_Gelir_Gider_Takip_App_V2.UserControls;
using Microsoft.Data.Sqlite;
using ReaLTaiizor.Enum.Metro;
using ReaLTaiizor.Enum.Poison;
using ReaLTaiizor.Forms;

namespace Borsa_Gelir_Gider_Takip_App_V2
{
    public partial class MainPanel : LostForm
    {
        MyContext _context = new MyContext();
        public MainPanel()
        {
            InitializeComponent();
            btnAyarlar.Visible = false;
            LostForm lostForm = new LostForm();
            lostForm.StartPosition = FormStartPosition.CenterScreen;
            lostForm.ShowInTaskbar = true;
            lostForm.MinimizeBox = true;
            lostForm.MaximizeBox = false;
            lostForm.Sizable = false;
            lostForm.ShowIcon = true;
            try
            {
                _context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı oluşturulurken hata oluştu: " + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainPanel_Load(object sender, EventArgs e)
        {

            if (!pnlMainPanel.Controls.Contains(ucMainPanel.Instance))
            {
                pnlMainPanel.Controls.Add(ucMainPanel.Instance);
                ucMainPanel.Instance.Dock = DockStyle.Fill;
                ucMainPanel.Instance.BringToFront();
            }
            else
            {
                ucMainPanel.Instance.BringToFront();
            }
        }
        private void btnPanel_Click(object sender, EventArgs e)
        {
            if (!pnlMainPanel.Controls.Contains(ucMainPanel.Instance))
            {
                pnlMainPanel.Controls.Clear(); // Clear previous controls if needed
                pnlMainPanel.Controls.Add(ucMainPanel.Instance);
                ucMainPanel.Instance.Dock = DockStyle.Fill;
                ucMainPanel.Instance.BringToFront();
            }

            else
            {
                ucMainPanel.Instance.BringToFront();
            }
        }

        private void btnEtfListesi_Click(object sender, EventArgs e)
        {
            if (!pnlMainPanel.Controls.Contains(ucEtfListesi.Instance))
            {
                pnlMainPanel.Controls.Clear(); // Clear previous controls if needed
                pnlMainPanel.Controls.Add(ucEtfListesi.Instance);
                ucEtfListesi.Instance.Dock = DockStyle.Fill;
                ucEtfListesi.Instance.BringToFront();
            }

            else
            {
                ucEtfListesi.Instance.BringToFront();
            }
        }

        private void btnEtfAlimlari_Click(object sender, EventArgs e)
        {
            if (!pnlMainPanel.Controls.Contains(ucEtfAlimListesi.Instance))
            {
                pnlMainPanel.Controls.Clear(); // Clear previous controls if needed
                pnlMainPanel.Controls.Add(ucEtfAlimListesi.Instance);
                ucEtfAlimListesi.Instance.Dock = DockStyle.Fill;
                ucEtfAlimListesi.Instance.BringToFront();
            }

            else
            {
                ucEtfAlimListesi.Instance.BringToFront();
            }
        }

        private void btnTemettuAlimleri_Click(object sender, EventArgs e)
        {
            if (!pnlMainPanel.Controls.Contains(ucTemettuler.Instance))
            {
                pnlMainPanel.Controls.Clear(); // Clear previous controls if needed
                pnlMainPanel.Controls.Add(ucTemettuler.Instance);
                ucTemettuler.Instance.Dock = DockStyle.Fill;
                ucTemettuler.Instance.BringToFront();
            }

            else
            {
                ucTemettuler.Instance.BringToFront();
            }
        }

        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var source = new SqliteConnection("Data Source=BorsaTakipDB.db;"))
                {
                    using (var connection = new SqliteConnection("Data Source=Yedek.db;"))
                    {
                        source.Open();
                        connection.Open();

                        source.BackupDatabase(connection, "main", "main");
                    }
                }
                MessageBox.Show("Yedekleme başarıyla tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yedekleme sırasında hata oluştu: " + ex.Message, "Yedekleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
