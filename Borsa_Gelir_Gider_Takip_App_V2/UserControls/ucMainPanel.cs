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
            Data();
        }

        private void Data()
        {

            using (_context = new MyContext())
            {
                var etfListesi = _context.EtfAdis.ToList();
                var etfDetay = _context.EtfDetays.ToList();
                var temettuListesi = _context.Temettus.ToList();

                if (etfDetay.Count > 0 && etfListesi.Count > 0 && temettuListesi.Count > 0)
                {
                    ucRapor[] ucRapors = new ucRapor[etfListesi.Count];

                    for (int i = 0; i < ucRapors.Length; i++)
                    {
                        ucRapors[i] = new ucRapor();
                        ucRapors[i].EtfAdi = etfListesi[i].Sembol;

                        ucRapors[i].LotAdedi = etfDetay.Sum(x => x.AlinanAdet).ToString();
                        ucRapors[i].ToplamOdenen = etfDetay.Sum(x => x.ToplamFiyat).ToString();
                        ucRapors[i].ToplamTemettuGeliri = temettuListesi.Sum(x => x.ToplamTutar).ToString("C2");

                        ucRapors[i].OrtalamaMaliyet = (etfDetay.Sum(x => x.ToplamFiyat) / etfDetay.Sum(x => x.AlinanAdet)).ToString("C2");

                        if (ucRapors[i].Controls.Count<0)
                            flwRaporPanel.Controls.Clear();
                        else
                            flwRaporPanel.Controls.Add(ucRapors[i]);
                    }
                }
            }

        }
    }
}
