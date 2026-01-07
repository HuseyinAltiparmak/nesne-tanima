using AkilliEgitimOtomasyonu._01_Entities;
using AkilliEgitimOtomasyonu._03_Business;
using DevExpress.XtraEditors;
using System;
using System.Drawing; // Point kullanımı için gerekli
using System.Windows.Forms;

namespace AkilliEgitimOtomasyonu._04_UI
{
    public partial class FrmGiris : DevExpress.XtraEditors.XtraForm
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        // --- GİRİŞ BUTONU ---
        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                GirisYoneticisi yonetici = new GirisYoneticisi();

                // Kullanıcı adı ve şifreyi kontrol et
                // Not: Eğer tasarımda TextBox ismini değiştirdiysen (örn: txtKullaniciAdi), burayı güncellemen gerekebilir.
                Kullanici girisYapan = yonetici.KullaniciGiris(txtTC.Text.Trim(), txtSifre.Text.Trim());

                if (girisYapan != null)
                {
                    // Giriş Başarılı -> Global değişkene ata
                    Program.AktifKullanici = girisYapan;

                    // --- DEĞİŞİKLİK BURADA: MESAJ KUTUSU SİLİNDİ ---
                    // Artık "Hoşgeldiniz" demeden direkt ana formu açıyor.

                    AnaForm anaForm = new AnaForm();
                    this.Hide();    // Giriş ekranını gizle
                    anaForm.Show(); // Ana ekranı aç
                }
            }
            catch (Exception ex)
            {
                // Hataları göstermeye devam et (Yanlış şifre vb.)
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- KAPAT BUTONU ---
        private void btnKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // --- FORMU SÜRÜKLEME KODLARI ---
        // Çerçevesiz form olduğu için bu kodlar pencereyi taşımanı sağlar.
        bool surukleniyor = false;
        Point baslangicNoktasi = new Point(0, 0);

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                surukleniyor = true;
                baslangicNoktasi = new Point(e.X, e.Y);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            surukleniyor = false;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (surukleniyor)
            {
                Point p = PointToScreen(e.Location);
                Location = new Point(p.X - baslangicNoktasi.X, p.Y - baslangicNoktasi.Y);
            }
        }
    }
}