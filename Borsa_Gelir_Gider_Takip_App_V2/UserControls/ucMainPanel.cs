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

                    ucRapors[i].LotAdedi = etfDetay.Where(p => p.EtfAdi == etfListesi[i].Sembol).Sum(x => x.AlinanAdet).ToString();
                    ucRapors[i].ToplamOdenen = etfDetay.Where(p => p.EtfAdi == etfListesi[i].Sembol).Sum(x => x.ToplamFiyat).ToString();
                    ucRapors[i].ToplamTemettuGeliri = temettuListesi.Where(p => p.EtfAdi == etfListesi[i].Sembol).Sum(x => x.ToplamTutar).ToString();

                    //var degerBul = etfDetay.Where(p => p.EtfAdi == ucRapors[i].EtfAdi).Sum(x => x.ToplamFiyat) / etfDetay.Where(p => p.EtfAdi == ucRapors[i].EtfAdi).Sum(x => x.AlinanAdet);


                    if (ucRapors[i].LotAdedi == 0.ToString())
                        ucRapors[i].OrtalamaMaliyet = 0.ToString();
                    else if ((etfDetay.Where(p => p.EtfAdi == ucRapors[i].EtfAdi).Sum(x => x.ToplamFiyat) / etfDetay.Where(p => p.EtfAdi == ucRapors[i].EtfAdi).Sum(x => x.AlinanAdet)).ToString().Length <= 4)
                        ucRapors[i].OrtalamaMaliyet = (etfDetay.Where(p => p.EtfAdi == ucRapors[i].EtfAdi).Sum(x => x.ToplamFiyat) / etfDetay.Where(p => p.EtfAdi == ucRapors[i].EtfAdi).Sum(x => x.AlinanAdet)).ToString();
                    else
                        ucRapors[i].OrtalamaMaliyet = (etfDetay.Where(p => p.EtfAdi == ucRapors[i].EtfAdi).Sum(x => x.ToplamFiyat) / etfDetay.Where(p => p.EtfAdi == ucRapors[i].EtfAdi).Sum(x => x.AlinanAdet)).ToString().Substring(0, 5);

                    ucRapors[i].TemettuileAlinan = etfDetay.Where(p => p.EtfAdi == etfListesi[i].Sembol).Sum(x => x.TemettuileAlınan).ToString();
                    if (ucRapors[i].Controls.Count < 0)
                        flwRaporPanel.Controls.Clear();
                    else
                        flwRaporPanel.Controls.Add(ucRapors[i]);
                }

            }

        }
    }
}
