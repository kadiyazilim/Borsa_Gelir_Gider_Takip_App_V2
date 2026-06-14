using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context;
using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;
using Borsa_Gelir_Gider_Takip_App_V2.ViewModels;
using MaterialSkin;
using System.Data;

namespace Borsa_Gelir_Gider_Takip_App_V2.UserControls
{
    public partial class ucEtfAlimListesi : UserControl
    {
        private static ucEtfAlimListesi _instance;
        public static ucEtfAlimListesi Instance
        {
            get
            {
                _instance = new ucEtfAlimListesi();
                return _instance;
            }
        }

        private readonly IDisposable resource = new System.IO.MemoryStream();
        MyContext _context;

        private string _getItem;
        public ucEtfAlimListesi()
        {
            InitializeComponent();
            ucEtfAlimListesi_Load();

        }

        private void ucEtfAlimListesi_Load()
        {
            txtAdetFiyati.Text = "0,00";
            txtKomisyon.Text = "0,00";
            // Numeric Textboxların sıfırlanması

            txtAlinanAdet.ResetText();
            txtTemettuileAlınan.ResetText();
            txtTemettuileAlınan.Visible = false;
            lblTemettuileAlinan.Visible = false;
            lblHedef.Text = "Hedef: 0 / Kalan: 0";
            EtfList();
        }


        #region Seçilen etf bilgilerini doldurup geri gönderme işlemleri
        private void EtfDetail(string getItem)
        {
            using (_context = new MyContext())
            {
                var result = _context.EtfAdis.FirstOrDefault(p => p.Sembol == getItem);
                if (result != null)
                {
                    EtfDetailList(result.Sembol);
                }
                else
                {
                    MessageBox.Show("Seçilen ETF alımı listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
        #endregion

        #region Uygulama yüklenirken yapılacak işlemler
        private void EtfList()
        {
            lstEtfList.Items.Clear();
            lstEtfList.BackColor = Color.FromArgb(63, 63, 70);
            try
            {
                using (_context = new MyContext())
                {
                    foreach (var item in _context.EtfAdis.OrderBy(p => p.Sembol).ToList())
                    {
                        MaterialListBoxItem listBox = new MaterialListBoxItem();
                        listBox.Text = item.Sembol;
                        lstEtfList.Items.Add(listBox);
                    }

                    foreach (var item in _context.EtfAdis.OrderBy(p => p.Sembol).ToList())
                    {
                        cmbByfAdi.Items.Add(item.Sembol);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ETF listesi yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ButonDurumu(true, false, false, false);

            lstvDetailList.View = View.Details;
            lstvDetailList.FullRowSelect = true;
            lstvDetailList.GridLines = true;
            lstvDetailList.Scrollable = true;


            lstvDetailList.Columns.Add("Id", 0);
            lstvDetailList.Columns.Add("Sembol", 80);
            lstvDetailList.Columns.Add("Alındığı Tarih", 180);
            lstvDetailList.Columns.Add("Adet Fiyatı", 110);
            lstvDetailList.Columns.Add("Toplam Tutar", 140);
            lstvDetailList.Columns.Add("Lot Adedi", 100);
            lstvDetailList.Columns.Add("Tem. ile Alınan", 140);
            lstvDetailList.Columns.Add("Vergi / Komisyon", 170);

        }
        #endregion

        #region Etf ye göre detayların listelenmesi
        private void EtfDetailList(object getItem)
        {
            if (getItem == null)
            {
                MessageBox.Show("Seçilen ETF alımı listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lstvDetailList.Items.Clear();

            try
            {
                using (_context = new MyContext())
                {
                    var result = _context.EtfDetays.Where(p => p.EtfAdi == getItem).OrderByDescending(p => p.AlisTarihi).ToList();
                    if (result.Count > 0)
                    {
                        var hedef = _context.EtfAdis.Where(p => p.Sembol == getItem);
                        var kalanHedef = result.Sum(p => p.AlinanAdet) + result.Sum(p => p.TemettuileAlınan) - hedef.Sum(p => p.HedefSayi);
                        if (kalanHedef == 0)
                        {
                            lblHedef.ForeColor = Color.Red;
                            lblHedef.Text = "Hedef: " + hedef.Sum(p => p.HedefSayi).ToString() + " /" + " Kalan: 0";
                        }

                        if (kalanHedef < 0)
                            lblHedef.Text = "Hedef: " + hedef.Sum(p => p.HedefSayi).ToString() + " /" + " Kalan: " + kalanHedef.ToString().TrimStart('-');

                        if (kalanHedef > 0)
                        {
                            lblHedef.ForeColor = Color.Red;
                            lblHedef.Text = "Hedef: " + hedef.Sum(p => p.HedefSayi).ToString() + " /" + " Kalan: -" + kalanHedef.ToString();
                        }

                        foreach (var item in result)
                        {
                            var listItemText = new ListViewItem(item.Id.ToString());
                            listItemText.Text = item.Id.ToString();
                            listItemText.SubItems.Add(item.EtfAdi);
                            listItemText.SubItems.Add(item.AlisTarihi.ToString("dd MMMM yyyy"));
                            listItemText.SubItems.Add("$ " + item.AdetFiyati.ToString("N2"));
                            listItemText.SubItems.Add("$ " + item.ToplamFiyat.ToString("N2"));
                            listItemText.SubItems.Add(item.AlinanAdet.ToString());
                            listItemText.SubItems.Add(item.TemettuileAlınan.ToString());
                            listItemText.SubItems.Add("$ " + item.Komisyon.ToString("N2"));
                            lstvDetailList.Items.Add(listItemText);
                        }
                    }
                    else
                    {
                        lblHedef.Text = "Hedef: 0 / Kalan: 0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ETF detayları yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Textboxlardaki Para maskeleme işlemleri
        private void txtAdetFiyati_KeyDown(object sender, KeyEventArgs e)
        {
            KeyOptions.KeyDown(sender, e);
        }

        private void txtAdetFiyati_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyOptions.KeyPress(sender, e);
        }

        private void txtToplamFiyat_KeyDown(object sender, KeyEventArgs e)
        {
            KeyOptions.KeyDown(sender, e);
        }

        private void txtToplamFiyat_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyOptions.KeyPress(sender, e);
        }

        private void txtKomisyon_KeyDown(object sender, KeyEventArgs e)
        {
            KeyOptions.KeyDown(sender, e);
        }

        private void txtKomisyon_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyOptions.KeyPress(sender, e);
        }
        #endregion

        #region Detay ekleme işlemi
        private void btnEkle_Click(object sender, EventArgs e)
        {
            var etfAdi = cmbByfAdi.Text;
            if (etfAdi == "")
            {
                MessageBox.Show("Lütfen ETF adını seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtAdetFiyati.Text, out decimal adetFiyat))
            {
                MessageBox.Show("Adet fiyatı geçerli bir sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(string.IsNullOrEmpty(txtAlinanAdet.Text) ? "0" : txtAlinanAdet.Text, out int alinanAdet))
            {
                MessageBox.Show("Alınan adet geçerli bir tam sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtKomisyon.Text, out decimal komisyon))
                komisyon = 0;

            if (!int.TryParse(string.IsNullOrEmpty(txtTemettuileAlınan.Text) ? "0" : txtTemettuileAlınan.Text, out int temettuileAlinan))
                temettuileAlinan = 0;

            decimal toplamFiyat = 0;
            var adetFiyati = string.IsNullOrEmpty(txtAdetFiyati.Text) ? 0 : adetFiyat;
            var alisTarihi = dtAlisTarihi.Value;

            if (alinanAdet > 0)
                toplamFiyat = adetFiyat * alinanAdet;

            if (temettuileAlinan > 0)
                toplamFiyat = adetFiyat * temettuileAlinan;

            if (adetFiyati <= 0)
            {
                MessageBox.Show("Lütfen adet fiyat bilgisini giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (_context = new MyContext())
                {
                    var newEtfDetay = new EtfDetay
                    {
                        EtfAdi = etfAdi,
                        AlisTarihi = alisTarihi,
                        AlinanAdet = alinanAdet,
                        AdetFiyati = adetFiyati,
                        ToplamFiyat = toplamFiyat,
                        Komisyon = komisyon,
                        TemettuileAlınan = temettuileAlinan
                    };
                    _getItem = newEtfDetay.EtfAdi;
                    _context.EtfDetays.Add(newEtfDetay);
                    _context.SaveChanges();
                    MessageBox.Show("ETF alımı başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetForm();
                    EtfDetailList(_getItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ETF alımı eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Detay güncelleme işlemi
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            var etfName = cmbByfAdi.Text;
            if (etfName == "")
            {
                MessageBox.Show("Lütfen ETF adını seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtAdetFiyati.Text, out decimal adetFiyat))
            {
                MessageBox.Show("Adet fiyatı geçerli bir sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(string.IsNullOrEmpty(txtAlinanAdet.Text) ? "0" : txtAlinanAdet.Text, out decimal alinanAdetLot))
            {
                MessageBox.Show("Alınan adet geçerli bir sayı olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var alisTarihi = dtAlisTarihi.Value;
            var alinanAdet = alinanAdetLot == 0 ? 0 : (int)alinanAdetLot;
            var adetFiyati = adetFiyat;
            var toplamFiyat = adetFiyat * alinanAdetLot;

            if (!decimal.TryParse(txtKomisyon.Text, out decimal komisyon))
                komisyon = 0;

            if (!int.TryParse(string.IsNullOrEmpty(txtTemettuileAlınan.Text) ? "0" : txtTemettuileAlınan.Text, out int temettuileAlinan))
                temettuileAlinan = 0;

            if (adetFiyati <= 0)
            {
                MessageBox.Show("Lütfen adet fiyat bilgisini giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (toplamFiyat <= 0)
            {
                MessageBox.Show("Lütfen toplam fiyat bilgisini giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (_context = new MyContext())
                {
                    var result = _context.EtfDetays.FirstOrDefault(p => p.Id.ToString() == _getItem);
                    if (result != null)
                    {
                        result.EtfAdi = etfName;
                        result.AlisTarihi = alisTarihi;
                        result.AlinanAdet = alinanAdet;
                        result.AdetFiyati = adetFiyati;
                        result.ToplamFiyat = toplamFiyat;
                        result.Komisyon = komisyon;
                        result.TemettuileAlınan = temettuileAlinan;
                        _context.Update(result);
                        _context.SaveChanges();
                        MessageBox.Show("Güncelleme işlemi başarılı oldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        EtfDetailList(result.EtfAdi);
                    }
                    else
                    {
                        MessageBox.Show("Güncellemek istediğiniz alım listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ETF alımı güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void ButonDurumu(bool ekle, bool guncelle, bool sil, bool reset)
        {
            btnEkle.Visible = ekle;
            btnGuncelle.Visible = guncelle;
            btnSil.Visible = sil;
            btnReset.Visible = reset;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var getItem = _getItem;

            if (getItem == null)
            {
                MessageBox.Show("Lütfen silinecek ETF alımını seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var confirmResult = MessageBox.Show("Seçilen ETF alımını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    using (_context = new MyContext())
                    {
                        var result = _context.EtfDetays.FirstOrDefault(p => p.Id.ToString() == getItem);
                        if (result != null)
                        {
                            _context.EtfDetays.Remove(result);
                            _context.SaveChanges();
                            MessageBox.Show("ETF alımı başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ButonDurumu(true, false, false, false);
                            EtfDetailList(result.EtfAdi);
                            ResetForm();
                        }
                        else
                        {
                            MessageBox.Show("Silmek istediğiniz ETF alımı listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ETF alımı silinirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lstEtfList_SelectedIndexChanged(object sender, MaterialListBoxItem selectedItem)
        {
            if (selectedItem != null)
            {
                _getItem = selectedItem.Text.ToString();
                EtfDetail(selectedItem.Text);
            }
            else
            {
                MessageBox.Show("Seçilen ETF alımı listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstvDetailList_SelectedIndexChanged(object sender, EventArgs e)
        {
            var getItem = lstvDetailList.SelectedItems;
            if (getItem.Count == 0)
                return;
            ButonDurumu(false, true, true, true);
            try
            {
                using (_context = new MyContext())
                {
                    var result = _context.EtfDetays.FirstOrDefault(p => p.Id.ToString() == getItem[0].Text);
                    if (result == null)
                    {
                        MessageBox.Show("Seçilen ETF alımı veritabanında bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    cmbByfAdi.Text = result.EtfAdi;
                    dtAlisTarihi.Value = result.AlisTarihi;
                    txtAlinanAdet.Text = result.AlinanAdet.ToString();
                    txtAdetFiyati.Text = result.AdetFiyati.ToString("N2");
                    txtKomisyon.Text = result.Komisyon.ToString("N2");
                    txtTemettuileAlınan.Text = result.TemettuileAlınan.ToString();
                    _getItem = result.Id.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ETF detayı yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            cmbByfAdi.SelectedIndex = -1;
            cmbByfAdi.Text = "";
            dtAlisTarihi.Value = DateTime.Now;
            txtAlinanAdet.ResetText();
            txtAdetFiyati.Text = "0,00";
            txtKomisyon.Text = "0,00";
            btnEkle.Visible = true;
            btnGuncelle.Visible = false;
            btnSil.Visible = false;
            btnReset.Visible = false;
        }

        private void chkTemettu_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTemettu.Checked == true)
            {
                txtTemettuileAlınan.Visible = true;
                lblTemettuileAlinan.Visible = true;
            }
            else
            {
                txtTemettuileAlınan.Visible = false;
                lblTemettuileAlinan.Visible = false;
            }
        }
    }
}
