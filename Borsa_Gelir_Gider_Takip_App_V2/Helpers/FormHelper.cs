using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Context;
using Borsa_Gelir_Gider_Takip_App_V2.EntityFramework.Models;
using MaterialSkin;
using MaterialSkin.Controls;

namespace Borsa_Gelir_Gider_Takip_App_V2.Helpers
{
    public static class FormHelper
    {
        public static void SetButtonVisibility(Button btnEkle, Button btnGuncelle, Button btnSil, Button btnReset,
            bool ekle, bool guncelle, bool sil, bool reset)
        {
            btnEkle.Visible = ekle;
            btnGuncelle.Visible = guncelle;
            btnSil.Visible = sil;
            btnReset.Visible = reset;
        }

        public static void LoadEtfSymbols(MyContext context, MaterialListBox listBox, ComboBox comboBox)
        {
            var etfList = context.EtfAdis.OrderBy(p => p.Sembol).ToList();

            foreach (var item in etfList)
            {
                MaterialListBoxItem listBoxItem = new MaterialListBoxItem();
                listBoxItem.Text = item.Sembol;
                listBox.Items.Add(listBoxItem);
            }

            foreach (var item in etfList)
            {
                comboBox.Items.Add(item.Sembol);
            }
        }

        public static void ConfigureListView(ListView listView)
        {
            listView.View = View.Details;
            listView.FullRowSelect = true;
            listView.GridLines = true;
            listView.Scrollable = true;
        }

        public static EtfAdi? FindEtfBySymbol(MyContext context, string sembol)
        {
            return context.EtfAdis.FirstOrDefault(p => p.Sembol == sembol);
        }

        public static void ResetComboAndDate(ComboBox comboBox, DateTimePicker datePicker)
        {
            comboBox.SelectedIndex = -1;
            comboBox.Text = "";
            datePicker.Value = DateTime.Now;
        }
    }
}
