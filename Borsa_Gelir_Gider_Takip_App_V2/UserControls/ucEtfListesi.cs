using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context;
using System.Data;

namespace Borsa_Gelir_Gider_Takip_App_V2.UserControls
{
    public partial class ucEtfListesi : UserControl, IDisposable
    {
        MyContext db = new MyContext();
        private bool _disposed;
        private static ucEtfListesi _instance;
        public static ucEtfListesi Instance
        {
            get
            {
                _instance = new ucEtfListesi();
                return _instance;
            }
        }
        public ucEtfListesi()
        {
            InitializeComponent();
            ucEtfListesi_Load();
        }

        private void ucEtfListesi_Load()
        {
            //db.Database.EnsureCreated();

            txtHedef.ResetText();
            btnStatus(true, false, false, false);

            lstEtfListesi.Items.Clear();
            lstEtfListesi.GridLines = true;
            lstEtfListesi.View = View.Details;
            lstEtfListesi.Font = new Font("Segoe UI", 12, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            lstEtfListesi.FullRowSelect = true;

            lstEtfListesi.Columns.Add("Sembol", 120);
            lstEtfListesi.Columns.Add("İsim", 620);
            lstEtfListesi.Columns.Add("Hedef Sayı", 150);

            GetList();
        }

        private void btnStatus(bool ekle, bool guncelle, bool sil, bool reset)
        {
            btnEkle.Visible = ekle;
            btnGuncelle.Visible = guncelle;
            btnSil.Visible = sil;
            btnReset.Visible = reset;
        }

        private void GetList()
        {
            lstEtfListesi.Items.Clear();
            var etfNames = db.EtfAdis.OrderBy(p => p.Sembol).ToList();

            foreach (var item in etfNames)
            {
                var listItem = new ListViewItem();
                listItem.Tag = item.Id;
                listItem.Text = item.Sembol;
                listItem.SubItems.Add(item.Isim);
                listItem.SubItems.Add(item.HedefSayi.ToString());

                lstEtfListesi.Items.Add(listItem);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            var etfname = txtEtfAdi.Text;
            var etfsembol = txtEtfSembol.Text.ToUpper();
            var etfhedefsayi = txtHedef;

            if (!string.IsNullOrEmpty(etfname) && !string.IsNullOrEmpty(etfsembol))
            {
                var existingEtf = db.EtfAdis.FirstOrDefault(p => p.Sembol == etfsembol);
                if (existingEtf != null)
                {
                    MessageBox.Show("Bu sembole sahip bir ETF zaten mevcut.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(string.IsNullOrEmpty(txtHedef.Text) ? "0" : txtHedef.Text, out int hedefSayi))
                {
                    MessageBox.Show("Hedef sayı geçerli bir sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var newEtf = new EntityFramework.Models.EtfAdi
                {
                    Isim = etfname,
                    Sembol = etfsembol,
                    HedefSayi = hedefSayi
                };
                db.EtfAdis.Add(newEtf);
                db.SaveChanges();
                MessageBox.Show($"{etfsembol} adlı ETF başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GetList();
            }
            else
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            var etfname = txtEtfAdi.Text;
            var etfsembol = txtEtfSembol.Text;
            var etfhedefsayi = txtHedef;

            if (!string.IsNullOrEmpty(etfname) && !string.IsNullOrEmpty(etfsembol))
            {
                if (!int.TryParse(lstEtfListesi.SelectedItems[0].Tag?.ToString(), out int selectedId))
                    return;

                if (!int.TryParse(string.IsNullOrEmpty(txtHedef.Text) ? "0" : txtHedef.Text, out int hedefSayi))
                {
                    MessageBox.Show("Hedef sayı geçerli bir sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var etfToUpdate = db.EtfAdis.FirstOrDefault(p => p.Id == selectedId);
                if (etfToUpdate != null)
                {
                    etfToUpdate.Isim = etfname;
                    etfToUpdate.Sembol = etfsembol;
                    etfToUpdate.HedefSayi = hedefSayi;
                    db.SaveChanges();

                    MessageBox.Show($"{etfsembol} adlı ETF başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GetList();
                }
            }
            else
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstEtfListesi_SelectedIndexChanged(object sender, EventArgs e)
        {
            var sembol = lstEtfListesi.SelectedItems;

            if (sembol.Count == 0)
                return;


            var selectedEtf = db.EtfAdis.FirstOrDefault(p => p.Sembol == sembol[0].Text);
            if (selectedEtf == null)
                return;

            txtEtfAdi.Text = selectedEtf.Isim;
            txtEtfSembol.Text = selectedEtf.Sembol;
            txtHedef.Text = selectedEtf.HedefSayi.ToString();
            btnStatus(false, true, true, true);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var sembol = lstEtfListesi.SelectedItems;
            if (sembol.Count == 0)
                return;
            var selectedEtf = db.EtfAdis.FirstOrDefault(p => p.Sembol == sembol[0].Text);
            if (selectedEtf != null)
            {
                var confirmResult = MessageBox.Show($"'{selectedEtf.Sembol}' adlı ETF'yi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirmResult == DialogResult.Yes)
                {
                    db.EtfDetays.RemoveRange(db.EtfDetays.Where(p => p.EtfAdi == selectedEtf.Sembol));
                    db.SaveChanges();
                    db.Temettus.RemoveRange(db.Temettus.Where(p => p.EtfAdi == selectedEtf.Sembol));
                    db.SaveChanges();
                    db.EtfAdis.Remove(selectedEtf);

                    db.SaveChanges();
                    MessageBox.Show($"{selectedEtf.Sembol} adlı ETF başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GetList();
                    txtEtfAdi.Clear();
                    txtEtfSembol.Clear();
                    txtHedef.ResetText();
                    btnStatus(true, false, false, false);
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtEtfAdi.Clear();
            txtEtfSembol.Clear();
            txtHedef.ResetText();
            btnSil.Visible = false;
            btnGuncelle.Visible = false;
            btnEkle.Visible = true;
            btnReset.Visible = false;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    db?.Dispose();
                }
                _disposed = true;
            }
        }

        public new void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
