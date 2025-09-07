using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context;
using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;
using Borsa_Gelir_Gider_Takip_App_V2.ViewModels;
using MaterialSkin;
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
    public partial class ucTemettuler : UserControl
    {
        private static ucTemettuler _instance;
        public static ucTemettuler Instance
        {
            get
            {
                _instance = new ucTemettuler();
                return _instance;
            }
        }

        MyContext _context;
        private string _selectedTemettu;
        public ucTemettuler()
        {
            InitializeComponent();
            ucTemettuler_Load();
        }

        private void ucTemettuler_Load()
        {
            TemettuList();
        }

        #region Seçilen etf bilgilerini doldurup geri gönderme işlemleri
        private void TemettuDetail(string getItem)
        {
            using (_context = new MyContext())
            {
                var result = _context.EtfAdis.FirstOrDefault(p => p.Sembol == getItem);
                if (result != null)
                {
                    TemettuDetailList(result.Sembol);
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
        private void TemettuList()
        {
            lstEtfList.Items.Clear();
            txtLotSayisi.ResetText();

            txtNetTutar.Text = "0,00";
            txtToplamTutar.Text = "0,00";
            txtIslemUcreti.Text = "0,00";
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

            lstvTemettuList.View = View.Details;
            lstvTemettuList.FullRowSelect = true;
            lstvTemettuList.GridLines = true;
            lstvTemettuList.Scrollable = true;

            lstvTemettuList.Columns.Add("Id", 0);
            lstvTemettuList.Columns.Add("Sembol", 120);
            lstvTemettuList.Columns.Add("Alındığı Tarih", 170);
            lstvTemettuList.Columns.Add("Net Tutar", 150);
            lstvTemettuList.Columns.Add("Toplam Tutar", 170);
            lstvTemettuList.Columns.Add("İşlem Ücreti", 150);
            lstvTemettuList.Columns.Add("Lot Sayısı", 115);
        }
        #endregion

        #region Etf ye göre temettülerin listelenmesi
        private void TemettuDetailList(object getItem)
        {

            if (getItem == null)
            {
                MessageBox.Show("Seçilen Temettü alımı listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lstvTemettuList.Items.Clear();

            using (_context = new MyContext())
            {
                var result = _context.Temettus.Where(p => p.EtfAdi == getItem).OrderByDescending(p => p.Tarih).ToList();
                if (result.Count > 0)
                {
                    foreach (var item in result)
                    {
                        var listItemText = new ListViewItem(item.Id.ToString());
                        listItemText.Text = item.Id.ToString();
                        listItemText.SubItems.Add(item.EtfAdi);
                        listItemText.SubItems.Add(item.Tarih.ToString("dd.MM.yyyy"));
                        listItemText.SubItems.Add("$ " + item.NetTutar.ToString("N2"));
                        listItemText.SubItems.Add("$ " + item.ToplamTutar.ToString("N2"));
                        listItemText.SubItems.Add("$ " + item.IslemUcreti.ToString("N2"));
                        listItemText.SubItems.Add(item.LotSayisi.ToString());
                        lstvTemettuList.Items.Add(listItemText);
                    }
                }
                else
                {
                    MessageBox.Show("Seçilen alım listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            }


        }
        #endregion

        #region Textboxlardaki Para maskeleme işlemleri
        private void txtToplamTutar_KeyDown(object sender, KeyEventArgs e)
        {
            KeyOptions.KeyDown(sender, e);
        }

        private void txtToplamTutar_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyOptions.KeyPress(sender, e);
        }

        private void txtNetTutar_KeyDown(object sender, KeyEventArgs e)
        {
            KeyOptions.KeyDown(sender, e);
        }

        private void txtNetTutar_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyOptions.KeyPress(sender, e);
        }

        private void txtIslemUcreti_KeyDown(object sender, KeyEventArgs e)
        {
            KeyOptions.KeyDown(sender, e);
        }

        private void txtIslemUcreti_KeyPress(object sender, KeyPressEventArgs e)
        {
            KeyOptions.KeyPress(sender, e);
        }
        #endregion

        private void ButonDurumu(bool ekle, bool guncelle, bool sil,bool reset)
        {
            btnEkle.Visible = ekle;
            btnGuncelle.Visible = guncelle;
            btnSil.Visible = sil;
            btnReset.Visible = reset;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            var etfAdi = cmbByfAdi.Text;
            var alisTarihi = dtAlisTarihi.Value;
            var netTutar = txtNetTutar.Text == "" ? 0 : Convert.ToDecimal(txtNetTutar.Text);
            var toplamTutar = txtToplamTutar.Text == "" ? 0 : Convert.ToDecimal(txtToplamTutar.Text);
            var islemUcreti = txtIslemUcreti.Text == "" ? 0 : Convert.ToDecimal(txtIslemUcreti.Text);
            var lotSayisi = txtLotSayisi.Text == "" ? 0 : Convert.ToInt32(txtLotSayisi.Text);

            if (etfAdi == "")
            {
                MessageBox.Show("Lütfen bir ETF seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (lotSayisi <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir lot sayısı giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (netTutar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir net tutar giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (toplamTutar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir toplam tutar giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (islemUcreti < 0)
            {
                MessageBox.Show("Lütfen geçerli bir işlem ücreti giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            using (_context = new MyContext())
            {
                var newTemettu = new Temettu
                {
                    EtfAdi = etfAdi,
                    Tarih = alisTarihi,
                    NetTutar = netTutar,
                    ToplamTutar = toplamTutar,
                    IslemUcreti = islemUcreti,
                    LotSayisi = lotSayisi
                };
                _context.Temettus.Add(newTemettu);
                _context.SaveChanges();
                MessageBox.Show("Temettü bilgisi başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);


                cmbByfAdi.SelectedIndex = -1;
                cmbByfAdi.Text = "";
                dtAlisTarihi.Value = DateTime.Now;
                txtNetTutar.Text = "0,00";
                txtToplamTutar.Text = "0,00";
                txtIslemUcreti.Text = "0,00";
                txtLotSayisi.ResetText();
                //TemettuList();
                lstvTemettuList.Items.Clear();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            var etfAdi = cmbByfAdi.Text;
            var alisTarihi = dtAlisTarihi.Value;
            var netTutar = txtNetTutar.Text == "" ? 0 : Convert.ToDecimal(txtNetTutar.Text);
            var toplamTutar = txtToplamTutar.Text == "" ? 0 : Convert.ToDecimal(txtToplamTutar.Text);
            var islemUcreti = txtIslemUcreti.Text == "" ? 0 : Convert.ToDecimal(txtIslemUcreti.Text);
            var lotSayisi = txtLotSayisi.Text == "" ? 0 : Convert.ToInt32(txtLotSayisi.Text);

            if (etfAdi == "")
            {
                MessageBox.Show("Lütfen bir ETF seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (lotSayisi <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir lot sayısı giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (netTutar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir net tutar giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (toplamTutar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir toplam tutar giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (islemUcreti < 0)
            {
                MessageBox.Show("Lütfen geçerli bir işlem ücreti giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            using (_context = new MyContext())
            {
                var result = _context.Temettus.FirstOrDefault(p => p.Id.ToString() == _selectedTemettu);

                if (result == null)
                {
                    MessageBox.Show("Güncellenecek temettü bilgisi bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    result.EtfAdi = etfAdi;
                    result.Tarih = alisTarihi;
                    result.NetTutar = netTutar;
                    result.ToplamTutar = toplamTutar;
                    result.IslemUcreti = islemUcreti;
                    result.LotSayisi = lotSayisi;

                    _context.Temettus.Update(result);
                    _context.SaveChanges();
                    MessageBox.Show("Temettü bilgisi başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }



                cmbByfAdi.SelectedIndex = -1;
                cmbByfAdi.Text = "";
                dtAlisTarihi.Value = DateTime.Now;
                txtNetTutar.Text = "0,00";
                txtToplamTutar.Text = "0,00";
                txtIslemUcreti.Text = "0,00";
                txtLotSayisi.ResetText();
                TemettuDetailList(result.EtfAdi);
            }
        }

        private void lstEtfList_SelectedIndexChanged(object sender, MaterialListBoxItem selectedItem)
        {
            if (selectedItem != null)
            {
                _selectedTemettu = selectedItem.Text;
                TemettuDetail(selectedItem.Text);
            }
        }

        private void lstvTemettuList_SelectedIndexChanged(object sender, EventArgs e)
        {
            var getItem = lstvTemettuList.SelectedItems;
            if (getItem.Count == 0)
                return;
            ButonDurumu(false, true, true,true);
            _selectedTemettu = getItem[0].SubItems[0].Text;
            using (_context = new MyContext())
            {
                var result = _context.Temettus.Find(Convert.ToInt32(getItem[0].SubItems[0].Text));
                if (result != null)
                {
                    _selectedTemettu = result.Id.ToString();
                    cmbByfAdi.Text = result.EtfAdi;
                    dtAlisTarihi.Value = result.Tarih;
                    txtNetTutar.Text = result.NetTutar.ToString("N2");
                    txtToplamTutar.Text = result.ToplamTutar.ToString("N2");
                    txtIslemUcreti.Text = result.IslemUcreti.ToString("N2");
                    txtLotSayisi.Text = result.LotSayisi.ToString();
                }
                else
                {
                    MessageBox.Show("Seçilen temettü bilgisi listede bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cmbByfAdi.SelectedIndex = -1;
            cmbByfAdi.Text = "";
            dtAlisTarihi.Value = DateTime.Now;
            txtNetTutar.Text = "0,00";
            txtToplamTutar.Text = "0,00";
            txtIslemUcreti.Text = "0,00";
            txtLotSayisi.ResetText();
            ButonDurumu(true, false, false, false);    
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var getTemettu = _selectedTemettu;
            if (getTemettu == null)
            {
                MessageBox.Show("Silinecek temettü bilgisi bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var dialogResult = MessageBox.Show("Seçilen temettü bilgisi silinecektir. Onaylıyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
                return;
            using (_context = new MyContext())
                {
                var result = _context.Temettus.FirstOrDefault(p => p.Id.ToString() == getTemettu);
                if (result == null)
                {
                    MessageBox.Show("Silinecek temettü bilgisi bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    _context.Temettus.Remove(result);
                    _context.SaveChanges();
                    MessageBox.Show("Temettü bilgisi başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                cmbByfAdi.SelectedIndex = -1;
                cmbByfAdi.Text = "";
                dtAlisTarihi.Value = DateTime.Now;
                txtNetTutar.Text = "0,00";
                txtToplamTutar.Text = "0,00";
                txtIslemUcreti.Text = "0,00";
                txtLotSayisi.ResetText();
                TemettuDetailList(result.EtfAdi);
                ButonDurumu(true, false, false, false);
            }
        }
    }
}