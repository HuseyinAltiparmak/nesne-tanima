using DevExpress.XtraEditors;
using System.Windows.Forms;

namespace AkilliEgitimOtomasyonu._04_UI.Araclar
{
    public static class MesajAraclari
    {
        public static void Bilgi(string mesaj)
        {
            XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Hata(string mesaj)
        {
            XtraMessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Uyari(string mesaj)
        {
            XtraMessageBox.Show(mesaj, "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static DialogResult Onay(string mesaj)
        {
            return XtraMessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }
    }
}