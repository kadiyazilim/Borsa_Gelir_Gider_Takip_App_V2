using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Borsa_Gelir_Gider_Takip_App_V2.ViewModels
{
    public class KeyOptions
    {
        public static void KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) || e.KeyChar == 45)
            {
                TextBox t = (TextBox)sender;
                int cursorPosition = t.Text.Length - t.SelectionStart;

                try
                {
                    if (e.KeyChar == 45)
                        t.Text = t.Text[0] == 45 ? t.Text = t.Text[1..] : "-" + t.Text;
                    else
                        if (t.Text.Length < 20)
                        t.Text = (decimal.Parse(t.Text.Insert(t.SelectionStart, e.KeyChar.ToString())
                                                .Replace(",", "").Replace(".", "")) / 100).ToString("N2");

                    t.SelectionStart = (t.Text.Length - cursorPosition < 0 ? 0 : t.Text.Length - cursorPosition);
                }
                catch (FormatException)
                {
                    t.Text = 0.ToString("N2");
                    t.SelectionStart = t.Text.Length;
                }
            }
            e.Handled = true;
        }

        public static void KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                TextBox t = (TextBox)sender;
                int cursorPosition = t.Text.Length - t.SelectionStart;

                string Left = t.Text.Substring(0, t.Text.Length - cursorPosition).Replace(".", "").Replace(",", "");
                string Right = t.Text.Substring(t.Text.Length - cursorPosition).Replace(".", "").Replace(",", "");

                if (Left.Length > 0)
                {
                    Left = Left.Remove(Left.Length - 1);
                    try
                    {
                        t.Text = (decimal.Parse(Left + Right) / 100).ToString("N2");
                        t.SelectionStart = (t.Text.Length - cursorPosition < 0 ? 0 : t.Text.Length - cursorPosition);
                    }
                    catch (FormatException)
                    {
                        t.Text = 0.ToString("N2");
                        t.SelectionStart = t.Text.Length;
                    }
                }
                e.Handled = true;
            }

            if (e.KeyCode == Keys.End)                                  // Treats End key
            {
                TextBox t = (TextBox)sender;
                t.SelectionStart = t.Text.Length;                       // Moves the cursor o the rightmost position
                e.Handled = true;
            }

            if (e.KeyCode == Keys.Home)                                 // Trata tecla Home
            {
                TextBox t = (TextBox)sender;
                t.Text = 0.ToString("N2");                              // Set field value to zero 
                t.SelectionStart = t.Text.Length;                       // Moves the cursor o the rightmost position
                e.Handled = true;
            }
        }
    }
}
