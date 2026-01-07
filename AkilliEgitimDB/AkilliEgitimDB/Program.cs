using System;
using System.Windows.Forms;
using AkilliEgitimOtomasyonu._01_Entities;
using AkilliEgitimOtomasyonu._04_UI;

namespace AkilliEgitimOtomasyonu
{
    static class Program
    {
        public static Kullanici AktifKullanici;

        [STAThread]
        static void Main()
        {
            try
            {
                DevExpress.UserSkins.BonusSkins.Register();
                DevExpress.Skins.SkinManager.EnableFormSkins();

                // En modern, yuvarlak hatlı, yumuşak tema
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("WXI Compact");
            }
            catch { }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmGiris());
        }
    }
}