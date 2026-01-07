using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Gradient için
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._02_DataAccess;
using AkilliEgitimOtomasyonu._03_Business;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogrenci
{
    public partial class FrmChatbot : DevExpress.XtraEditors.XtraForm
    {
        YapayZekaServisi aiServisi = new YapayZekaServisi();
        MateryalDAL materyalDAL = new MateryalDAL();
        EgitimDAL egitimDAL = new EgitimDAL();

        public FrmChatbot()
        {
            InitializeComponent();
        }

        // --- ANA FORM GİBİ MODERN GÖRÜNÜM (GRADIENT) ---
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
        }

        private void FrmChatbot_Load(object sender, EventArgs e)
        {
            try
            {
                // Dersleri ComboBox'a doldur
                lkpDersler.Properties.DataSource = egitimDAL.DersleriGetir();
                lkpDersler.Properties.DisplayMember = "DersAdi";
                lkpDersler.Properties.ValueMember = "DersID";

                // Başlangıç Mesajı
                memoChat.Text = "ASİSTAN: Merhaba! Ben senin yapay zeka eğitim asistanınım. \r\n" +
                                "Lütfen yukarıdan bir ders seç ve o dersin PDF içeriği ile ilgili bana soru sor.\r\n" +
                                "--------------------------------------------------------\r\n";
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Ders listesi yüklenemedi: " + ex.Message);
            }
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            if (lkpDersler.EditValue == null)
            {
                MesajAraclari.Uyari("Lütfen önce bir ders seçiniz.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSoru.Text)) return;

            // UI Hazırlığı
            string soru = txtSoru.Text;
            memoChat.Text += $"\r\nSİZ: {soru}\r\n";
            txtSoru.Text = "";

            btnGonder.Enabled = false;
            btnGonder.Text = "BEKLEYİN...";
            lblDurum.Text = "Yapay zeka düşünüyor... Lütfen bekleyin.";
            lblDurum.ForeColor = Color.Yellow;

            // Scroll'u aşağı indir
            memoChat.SelectionStart = memoChat.Text.Length;
            memoChat.ScrollToCaret();

            try
            {
                // 1. Veritabanından PDF metnini çek
                int dersID = Convert.ToInt32(lkpDersler.EditValue);
                string dersMetni = materyalDAL.DersMetniniGetir(dersID);

                // 2. Eğer PDF yoksa veya metin boşsa uyar
                if (string.IsNullOrWhiteSpace(dersMetni))
                {
                    memoChat.Text += "\r\nSİSTEM: Bu ders için sistemde kayıtlı PDF metni bulunamadı.\r\n";
                    memoChat.Text += "Lütfen öğretmeninize materyal yüklemesi için haber verin.\r\n----------------\r\n";
                    return;
                }

                // 3. API'ye gönder
                string cevap = await aiServisi.CevapUret(dersMetni, soru);

                // 4. Cevabı yazdır
                memoChat.Text += $"\r\nASİSTAN: {cevap}\r\n";
                memoChat.Text += "--------------------------------------------------------\r\n";

                memoChat.SelectionStart = memoChat.Text.Length;
                memoChat.ScrollToCaret();
            }
            catch (Exception ex)
            {
                memoChat.Text += $"\r\nHATA: {ex.Message}\r\n";
            }
            finally
            {
                btnGonder.Enabled = true;
                btnGonder.Text = "GÖNDER";
                lblDurum.Text = "Yapay zeka yanıt verdi.";
                lblDurum.ForeColor = Color.Lime; // Yeşil
            }
        }
    }
}