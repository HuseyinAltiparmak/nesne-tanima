using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Gradient
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._02_DataAccess;
using AkilliEgitimOtomasyonu._01_Entities;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogretmen
{
    public partial class FrmDevamsizlikEkle : DevExpress.XtraEditors.XtraForm
    {
        EgitimDAL egitimDAL = new EgitimDAL();
        KullaniciDAL kullaniciDAL = new KullaniciDAL();

        public FrmDevamsizlikEkle()
        {
            InitializeComponent();
        }

        // --- MODERN ARKA PLAN ---
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                                                                     Color.FromArgb(20, 30, 48),
                                                                     Color.FromArgb(36, 59, 85),
                                                                     90F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();

            // Kartı Ortala
            if (pnlAna != null)
            {
                pnlAna.Location = new Point(
                    (this.ClientSize.Width - pnlAna.Width) / 2,
                    (this.ClientSize.Height - pnlAna.Height) / 2
                );
            }
        }

        private void FrmDevamsizlikEkle_Load(object sender, EventArgs e)
        {
            // Öğrencileri yükle
            lkpOgrenci.Properties.DataSource = kullaniciDAL.OgrencileriGetir();
            lkpOgrenci.Properties.DisplayMember = "Ad";
            lkpOgrenci.Properties.ValueMember = "KullaniciID";

            // Bugünün tarihi
            dateTarih.DateTime = DateTime.Now;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (lkpOgrenci.EditValue == null)
            {
                MesajAraclari.Uyari("Lütfen bir öğrenci seçiniz.");
                return;
            }

            try
            {
                Devamsizlik dv = new Devamsizlik
                {
                    OgrenciID = Convert.ToInt32(lkpOgrenci.EditValue),
                    Tarih = dateTarih.DateTime,
                    Durum = chkDurum.Checked, // Switch açık ise (Devamsız)
                    Aciklama = txtAciklama.Text
                };

                egitimDAL.DevamsizlikEkle(dv);
                MesajAraclari.Bilgi("Devamsızlık bilgisi başarıyla kaydedildi.");

                // Formu temizle
                txtAciklama.Text = "";
                chkDurum.Checked = false;
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Hata: " + ex.Message);
            }
        }
    }
}