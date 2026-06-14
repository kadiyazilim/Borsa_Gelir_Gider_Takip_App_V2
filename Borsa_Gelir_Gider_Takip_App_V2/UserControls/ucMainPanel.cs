using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context;
using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;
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
    public partial class ucMainPanel : UserControl
    {
        private static ucMainPanel _instance;
        public static ucMainPanel Instance
        {
            get
            {
                _instance = new ucMainPanel();
                return _instance;
            }
        }

        MyContext _context;
        public ucMainPanel()
        {
            InitializeComponent();
            //flwRaporPanel.AutoScroll = true;
            Data();
        }

        private void Data()
        {
            try
            {
                using (_context = new MyContext())
                {
                    var etfListesi = _context.EtfAdis.ToList();
                    var etfDetay = _context.EtfDetays.ToList();
                    var temettuListesi = _context.Temettus.ToList();

                    ucRapor[] ucRapors = new ucRapor[etfListesi.Count];

                    for (int i = 0; i < ucRapors.Length; i++)
                    {
                        ucRapors[i] = new ucRapor();
                        ucRapors[i].EtfAdi = etfListesi[i].Sembol;

                        var toplamFiyat = etfDetay.Where(p => p.EtfAdi == etfListesi[i].Sembol).Sum(x => x.ToplamFiyat);
                        var alinanAdet = etfDetay.Where(p => p.EtfAdi == etfListesi[i].Sembol).Sum(x => x.AlinanAdet);

                        ucRapors[i].LotAdedi = alinanAdet.ToString();
                        ucRapors[i].ToplamOdenen = toplamFiyat.ToString();
                        ucRapors[i].ToplamTemettuGeliri = temettuListesi.Where(p => p.EtfAdi == etfListesi[i].Sembol).Sum(x => x.ToplamTutar).ToString();

                        if (alinanAdet == 0)
                        {
                            ucRapors[i].OrtalamaMaliyet = 0.ToString();
                        }
                        else
                        {
                            var ortalama = toplamFiyat / alinanAdet;
                            var ortalamaStr = ortalama.ToString();
                            ucRapors[i].OrtalamaMaliyet = ortalamaStr.Length <= 4 ? ortalamaStr : ortalamaStr.Substring(0, 5);
                        }

                        ucRapors[i].TemettuileAlinan = etfDetay.Where(p => p.EtfAdi == etfListesi[i].Sembol).Sum(x => x.TemettuileAlınan).ToString();
                        flwRaporPanel.Controls.Add(ucRapors[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor verileri yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
