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
    public partial class FrmNotGiris : DevExpress.XtraEditors.XtraForm
    {
        EgitimDAL egitimDAL = new EgitimDAL();
        KullaniciDAL kullaniciDAL = new KullaniciDAL();

        public FrmNotGiris()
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

        private void FrmNotGiris_Load(object sender, EventArgs e)
        {
            try
            {
                lkpOgrenci.Properties.DataSource = kullaniciDAL.OgrencileriGetir();
                lkpOgrenci.Properties.DisplayMember = "Ad";
                lkpOgrenci.Properties.ValueMember = "KullaniciID";

                lkpDers.Properties.DataSource = egitimDAL.DersleriGetir();
                lkpDers.Properties.DisplayMember = "DersAdi";
                lkpDers.Properties.ValueMember = "DersID";
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Veriler yüklenirken hata: " + ex.Message);
            }
        }

        // Not girildikçe ortalamayı anlık hesapla
        private void Puan_Changed(object sender, EventArgs e)
        {
            try
            {
                int s1 = string.IsNullOrEmpty(txtSinav1.Text) ? 0 : Convert.ToInt32(txtSinav1.Text);
                int s2 = string.IsNullOrEmpty(txtSinav2.Text) ? 0 : Convert.ToInt32(txtSinav2.Text);

                decimal ort = (s1 + s2) / 2.0m;

                // Ortalamayı yazdır
                lblOrtalamaDeger.Text = ort.ToString("0.0");

                // Renk Değişimi (Geçti/Kaldı)
                if (ort >= 50) lblOrtalamaDeger.ForeColor = Color.FromArgb(46, 204, 113); // Yeşil
                else lblOrtalamaDeger.ForeColor = Color.FromArgb(231, 76, 60); // Kırmızı
            }
            catch { }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (lkpOgrenci.EditValue == null || lkpDers.EditValue == null)
            {
                MesajAraclari.Uyari("Lütfen öğrenci ve ders seçiniz.");
                return;
            }

            try
            {
                int s1 = string.IsNullOrEmpty(txtSinav1.Text) ? 0 : Convert.ToInt32(txtSinav1.Text);
                int s2 = string.IsNullOrEmpty(txtSinav2.Text) ? 0 : Convert.ToInt32(txtSinav2.Text);
                decimal ort = (s1 + s2) / 2.0m;

                NotBilgisi not = new NotBilgisi
                {
                    OgrenciID = Convert.ToInt32(lkpOgrenci.EditValue),
                    DersID = Convert.ToInt32(lkpDers.EditValue),
                    Sinav1 = s1,
                    Sinav2 = s2,
                    Ortalama = ort
                };

                egitimDAL.NotEkleGuncelle(not);
                MesajAraclari.Bilgi("Not başarıyla kaydedildi.");

                // Kutuları temizle
                txtSinav1.Text = "";
                txtSinav2.Text = "";
                lblOrtalamaDeger.Text = "0";
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Kaydetme hatası: " + ex.Message);
            }
        }
    }
}