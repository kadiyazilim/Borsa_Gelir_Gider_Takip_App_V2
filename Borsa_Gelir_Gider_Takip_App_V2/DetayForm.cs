using ReaLTaiizor.Forms;

namespace Borsa_Gelir_Gider_Takip_App_V2
{
    public partial class DetayForm : LostForm
    {
        public string etfAdi;
        public DetayForm(string _etfAdi)
        {
            InitializeComponent();
            this.etfAdi = _etfAdi;

            DetayForm_Load();
        }

        private void DetayForm_Load()
        {
            this.Text = etfAdi + " Detayları";
        }
    }
}
