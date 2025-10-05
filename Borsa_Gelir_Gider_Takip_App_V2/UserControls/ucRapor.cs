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
    public partial class ucRapor : UserControl
    {
        public ucRapor()
        {
            InitializeComponent();
        }

        private string _lotAdedi;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Category("Custom Properties")]
        public string LotAdedi
        {
            get { return _lotAdedi; }
            set
            {
                _lotAdedi = value;
                lblLotAdedi.Text = value; // Assuming lblLotAdedi is a Label control on the UserControl
            }

        }

        private string _toplamOdenen;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Category("Custom Properties")]
        public string ToplamOdenen
        {
            get { return _toplamOdenen; }
            set
            {
                _toplamOdenen = value;
                lblToplamOdenenMeblag.Text = "$ " + value; // Assuming lblToplamOdenen is a Label control on the UserControl
            }
        }

        private string _toplamTemettuGeliri;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Category("Custom Properties")]
        public string ToplamTemettuGeliri
        {
            get { return _toplamTemettuGeliri; }
            set
            {
                _toplamTemettuGeliri = value;
                lblToplamTemettuGeliri.Text = "$ " + value; // Assuming lblToplamTemettuGeliri is a Label control on the UserControl
            }
        }

        private string _ortalamaMaliyet;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Category("Custom Properties")]
        public string OrtalamaMaliyet
        {
            get { return _ortalamaMaliyet; }
            set
            {
                _ortalamaMaliyet = value;
                lblOrtalamaMaliyet.Text = "$ " + value; // Assuming lblOrtalamaMaliyet is a Label control on the UserControl
            }
        }

        private string _etfAdi;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Category("Custom Properties")]
        public string EtfAdi
        {
            get { return _etfAdi; }
            set
            {
                _etfAdi = value;
                lblEtfAdi.Text = value; // Assuming lblEtfAdi is a Label control on the UserControl
            }
        }

        private string _temettuileAlinan;

        //private void btnGuncelle_Click(object sender, EventArgs e)
        //{
        //    DetayForm detayForm = new DetayForm(_etfAdi);
        //    detayForm.ShowDialog();
        //}

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Category("Custom Properties")]
        public string TemettuileAlinan
        {
            get { return _temettuileAlinan; }
            set
            {
                _temettuileAlinan = value;
                lblTemettuileAlinan.Text = value; // Assuming lblTemettuIleAlinan is a Label control on the UserControl
            }
        }
    }
}
