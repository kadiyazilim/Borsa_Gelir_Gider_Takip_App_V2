namespace Borsa_Gelir_Gider_Takip_App_V2.Helpers
{
    public static class NavigationHelper
    {
        public static void ShowUserControl(Panel panel, UserControl control, bool clearExisting = true)
        {
            if (!panel.Controls.Contains(control))
            {
                if (clearExisting)
                    panel.Controls.Clear();
                panel.Controls.Add(control);
                control.Dock = DockStyle.Fill;
                control.BringToFront();
            }
            else
            {
                control.BringToFront();
            }
        }
    }
}
