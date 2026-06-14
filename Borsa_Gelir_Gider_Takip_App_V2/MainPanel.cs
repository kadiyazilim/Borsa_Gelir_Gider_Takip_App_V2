using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context;
using Borsa_Gelir_Gider_Takip_App_V2.UserControls;
using Microsoft.Data.Sqlite;
using ReaLTaiizor.Enum.Metro;
using ReaLTaiizor.Enum.Poison;
using ReaLTaiizor.Forms;
using System.Configuration;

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
            _context.Database.EnsureCreated();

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
            var sourceConnStr = ConfigurationManager.ConnectionStrings["BorsaTakipDB"]?.ConnectionString
                ?? "Data Source=BorsaTakipDB.db;";
            var backupConnStr = ConfigurationManager.ConnectionStrings["YedekDB"]?.ConnectionString
                ?? "Data Source=Yedek.db;";

            using (var source = new SqliteConnection(sourceConnStr))
            {
                using (var connection = new SqliteConnection(backupConnStr))
                {
                    source.Open();
                    connection.Open();
                    
                    source.BackupDatabase(connection,"main","main");
                    source.Close();
                    connection.Close();
                }
            }
        }
    }
}
