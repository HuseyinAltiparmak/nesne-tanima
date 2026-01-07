using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

// Modüller
using AkilliEgitimOtomasyonu._04_UI.Moduller.Ogretmen;
using AkilliEgitimOtomasyonu._04_UI.Moduller.Ogrenci;
using AkilliEgitimOtomasyonu._04_UI.Moduller.Veli;

namespace AkilliEgitimOtomasyonu._04_UI
{
    public partial class AnaForm : DevExpress.XtraEditors.XtraForm
    {
        public AnaForm()
        {
            InitializeComponent();

            this.Load += AnaForm_Load;

            // Saat
            timerSaat.Interval = 1000;
            timerSaat.Tick += (s, e) => {
                lblSaat.Text = DateTime.Now.ToString("HH:mm");
                lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy dddd");
            };
            timerSaat.Start();

            // Çıkış
            btnCikis.Click += (s, e) => {
                if (XtraMessageBox.Show("Çıkış yapılsın mı?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Program.AktifKullanici = null;
                    Application.Restart();
                }
            };

            BaglaTileEvents();
        }

        // --- ARKA PLAN (KOYU GRADIENT) ---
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

        private void AnaForm_Load(object sender, EventArgs e)
        {
            if (Program.AktifKullanici != null)
            {
                lblHosgeldin.Text = $"Merhaba, {Program.AktifKullanici.Ad}";
                lblRol.Text = $"{Program.AktifKullanici.Rol} Hesabı";

                // Grupları Gizle
                groupOgretmen.Visible = false;
                groupOgrenci.Visible = false;
                groupVeli.Visible = false;

                switch (Program.AktifKullanici.Rol)
                {
                    case "Ogretmen": groupOgretmen.Visible = true; break;
                    case "Ogrenci": groupOgrenci.Visible = true; break;
                    case "Veli": groupVeli.Visible = true; break;
                }
            }
            else
            {
                this.Close();
            }
        }

        private void BaglaTileEvents()
        {
            // Öğretmen
            tileNotGiris.ItemClick += (s, e) => FormAc(new FrmNotGiris());
            tileDevamsizlikEkle.ItemClick += (s, e) => FormAc(new FrmDevamsizlikEkle());
            tileDersProgramiDuzenle.ItemClick += (s, e) => FormAc(new FrmDersProgramiDuzenle());
            tilePdfYukle.ItemClick += (s, e) => FormAc(new FrmMateryalYukle());
            tileMateryalOgretmen.ItemClick += (s, e) => FormAc(new FrmMateryalListesi());

            // Öğrenci
            tileChatbot.ItemClick += (s, e) => FormAc(new Moduller.Ogrenci.FrmChatbot());
            tileNotlarim.ItemClick += (s, e) => FormAc(new FrmNotlarim());
            tileDevamsizlikDurumu.ItemClick += (s, e) => FormAc(new FrmDevamsizlikDurumu());
            tileDersProgramiGor.ItemClick += (s, e) => FormAc(new FrmDersProgrami());
            tileMateryalOgrenci.ItemClick += (s, e) => FormAc(new FrmMateryalListesi());

            // Veli
            tileVeliNotlar.ItemClick += (s, e) => FormAc(new FrmOgrenciNotlari());
            tileVeliDevamsizlik.ItemClick += (s, e) => FormAc(new FrmOgrenciDevamsizlik());
        }

        private void FormAc(Form frm)
        {
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {

        }
    }
}