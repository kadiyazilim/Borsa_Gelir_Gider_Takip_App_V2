using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context;
using Borsa_Gelir_Gider_Takip_App_V2.Helpers;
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
            _context.Database.EnsureCreated();

        }

        private void MainPanel_Load(object sender, EventArgs e)
        {
            NavigationHelper.ShowUserControl(pnlMainPanel, ucMainPanel.Instance, clearExisting: false);
        }

        private void btnPanel_Click(object sender, EventArgs e)
        {
            NavigationHelper.ShowUserControl(pnlMainPanel, ucMainPanel.Instance);
        }

        private void btnEtfListesi_Click(object sender, EventArgs e)
        {
            NavigationHelper.ShowUserControl(pnlMainPanel, ucEtfListesi.Instance);
        }

        private void btnEtfAlimlari_Click(object sender, EventArgs e)
        {
            NavigationHelper.ShowUserControl(pnlMainPanel, ucEtfAlimListesi.Instance);
        }

        private void btnTemettuAlimleri_Click(object sender, EventArgs e)
        {
            NavigationHelper.ShowUserControl(pnlMainPanel, ucTemettuler.Instance);
        }

        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            using (var source = new SqliteConnection("Data Source=BorsaTakipDB.db;"))
            {
                using (var connection = new SqliteConnection("Data Source=Yedek.db;"))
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
