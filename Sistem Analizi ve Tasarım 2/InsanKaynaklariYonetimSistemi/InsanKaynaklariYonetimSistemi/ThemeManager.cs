using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace InsanKaynaklariYonetimSistemi
{
    internal class ThemeManager
    {
        public static void TemaUygula(Control parentControl)
        {
            // Formun (veya panelin) arka plan rengini ve fontunu ayarla
            parentControl.BackColor = Color.FromArgb(240, 242, 245); // Açık gri modern arka plan
            parentControl.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            foreach (Control kontrol in parentControl.Controls)
            {
                // Eğer kontrol bir Buton ise:
                if (kontrol is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = Color.FromArgb(88, 103, 221); // Modern Mavi
                    btn.ForeColor = Color.White;
                    btn.Cursor = Cursors.Hand;
                }
                // Eğer kontrol bir TextBox (Metin Kutusu) ise:
                else if (kontrol is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.BackColor = Color.White;
                }
                // Eğer kontrol bir DataGridView (Tablo) ise:
                else if (kontrol is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.None;
                    // Diğer tablo ayarlarınız...
                }

                // Eğer bu kontrolün içinde başka kontroller varsa (örneğin Panel içindeki butonlar)
                // Kodu kendi kendini çağırarak (recursive) onların da içine girmesini sağlıyoruz.
                if (kontrol.HasChildren)
                {
                    TemaUygula(kontrol);
                }
            }
        }

    }
}
