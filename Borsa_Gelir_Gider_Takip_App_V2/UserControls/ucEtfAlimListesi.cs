using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context;
using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;
using Borsa_Gelir_Gider_Takip_App_V2.ViewModels;
using MaterialSkin;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            txtToplamFiyat.Text = "0,00";
            // Numeric Textboxların sıfırlanması

            txtAlinanAdet.ResetText();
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

            ButonDurumu(true, false, false,false);

            lstvDetailList.View = View.Details;
            lstvDetailList.FullRowSelect = true;
            lstvDetailList.GridLines = true;
            lstvDetailList.Scrollable = true;


            lstvDetailList.Columns.Add("Id", 0);
            lstvDetailList.Columns.Add("Sembol", 90);
            lstvDetailList.Columns.Add("Alındığı Tarih", 160);
            lstvDetailList.Columns.Add("Alış Fiyatı", 130);
            lstvDetailList.Columns.Add("Toplam Tutar", 150);
            lstvDetailList.Columns.Add("Alınan Adet", 140);
            lstvDetailList.Columns.Add("Vergi / Komisyon", 200);
            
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

            using (_context = new MyContext())
            {
                var result = _context.EtfDetays.Where(p => p.EtfAdi == getItem).OrderByDescending(p => p.AlisTarihi).ToList();
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        var listItemText = new ListViewItem(item.Id.ToString());
                        listItemText.Text = item.Id.ToString();
                        listItemText.SubItems.Add(item.EtfAdi);
                        listItemText.SubItems.Add(item.AlisTarihi.ToString("dd.MM.yyyy"));
                        listItemText.SubItems.Add("$ " + item.AdetFiyati.ToString("N2"));
                        listItemText.SubItems.Add("$ " + item.ToplamFiyat.ToString("N2"));
                        listItemText.SubItems.Add(item.AlinanAdet.ToString());
                        listItemText.SubItems.Add("$ " + item.Komisyon.ToString("N2"));
                        lstvDetailList.Items.Add(listItemText);
                    }
                }
                else
                {
                    MessageBox.Show("Seçilen ETF alımı listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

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
            var alisTarihi = dtAlisTarihi.Value;
            var alinanAdet = txtAlinanAdet.Text == "" ? 0 : Convert.ToInt32(txtAlinanAdet.Text);
            var adetFiyati = txtAdetFiyati.Text == "" ? 0 : Convert.ToDecimal(txtAdetFiyati.Text);
            var toplamFiyat = txtToplamFiyat.Text == "" ? 0 : Convert.ToDecimal(txtToplamFiyat.Text);
            var komisyon = txtKomisyon.Text == "" ? 0 : Convert.ToDecimal(txtKomisyon.Text);

            if (etfAdi == "")
            {
                MessageBox.Show("Lütfen ETF adını seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (alinanAdet <= 0)
            {
                MessageBox.Show("Lütfen alınan adet bilgisini giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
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
            using (_context = new MyContext())
            {
                var newEtfDetay = new EtfDetay
                {
                    EtfAdi = etfAdi,
                    AlisTarihi = alisTarihi,
                    AlinanAdet = alinanAdet,
                    AdetFiyati = adetFiyati,
                    ToplamFiyat = toplamFiyat,
                    Komisyon = komisyon
                };
                _context.EtfDetays.Add(newEtfDetay);
                _context.SaveChanges();
                MessageBox.Show("ETF alımı başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EtfDetailList(_getItem);
            }
        }
        #endregion

        #region Detay güncelleme işlemi
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            var etfName = cmbByfAdi.Text;
            var alisTarihi = dtAlisTarihi.Value;
            var alinanAdet = txtAlinanAdet.Text == "" ? 0 : Convert.ToInt32(txtAlinanAdet.Text);
            var adetFiyati = txtAdetFiyati.Text == "" ? 0 : Convert.ToDecimal(txtAdetFiyati.Text);
            var toplamFiyat = txtToplamFiyat.Text == "" ? 0 : Convert.ToDecimal(txtToplamFiyat.Text);
            var komisyon = txtKomisyon.Text == "" ? 0 : Convert.ToDecimal(txtKomisyon.Text);

            if (etfName == "")
            {
                MessageBox.Show("Lütfen ETF adını seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (alinanAdet <= 0)
            {
                MessageBox.Show("Lütfen alınan adet bilgisini giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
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
                    _context.Update(result);
                    _context.SaveChanges();
                    MessageBox.Show("Güncelleme işlemi başarılı oldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    EtfDetailList(result.EtfAdi);
                }
                else
                {
                    MessageBox.Show("Güncellemek istediğiniz alım listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
        #endregion

        private void ButonDurumu(bool ekle, bool guncelle, bool sil,bool reset)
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
                        return;
                    }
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
            ButonDurumu(false, true, true,true);
            using (_context = new MyContext())
            {
                var result = _context.EtfDetays.FirstOrDefault(p => p.Id.ToString() == getItem[0].Text);
                cmbByfAdi.Text = result.EtfAdi;
                dtAlisTarihi.Value = result.AlisTarihi;
                txtAlinanAdet.Text = result.AlinanAdet.ToString();
                txtAdetFiyati.Text = result.AdetFiyati.ToString("N2");
                txtToplamFiyat.Text = result.ToplamFiyat.ToString("N2");
                txtKomisyon.Text = result.Komisyon.ToString("N2");
                _getItem = result.Id.ToString();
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
            txtToplamFiyat.Text = "0,00";
            txtKomisyon.Text = "0,00";
            btnEkle.Visible = true;
            btnGuncelle.Visible = false;
            btnSil.Visible = false;
            btnReset.Visible = false;
        }
    }
}
