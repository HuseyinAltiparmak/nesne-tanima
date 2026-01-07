using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Gradient için gerekli
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._02_DataAccess;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogrenci
{
    public partial class FrmDevamsizlikDurumu : DevExpress.XtraEditors.XtraForm
    {
        EgitimDAL dal = new EgitimDAL();

        public FrmDevamsizlikDurumu()
        {
            InitializeComponent();
        }

        // --- MODERN ARKA PLAN (KOYU GRADIENT) ---
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Ana Form ile aynı renk tonları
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

        private void FrmDevamsizlikDurumu_Load(object sender, EventArgs e)
        {
            try
            {
                // Giriş yapan öğrencinin devamsızlığını getir
                gridControl1.DataSource = dal.DevamsizlikListele(Program.AktifKullanici.KullaniciID);

                // --- TABLO GÖRSEL İYİLEŞTİRMELERİ ---

                // 1. Grid Kenarlıklarını Kaldır
                gridView1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                gridControl1.Padding = new Padding(10);

                // 2. Renk Ayarları (İçerik)
                gridView1.Appearance.Empty.BackColor = Color.Transparent;
                gridView1.Appearance.Row.BackColor = Color.White;
                gridView1.Appearance.EvenRow.BackColor = Color.FromArgb(245, 245, 245); // Hafif gri

                // 3. Başlık Satırını Özelleştir (Koyu Lacivert)
                gridView1.Appearance.HeaderPanel.BackColor = Color.FromArgb(52, 73, 94);
                gridView1.Appearance.HeaderPanel.ForeColor = Color.White;

                // 4. Hizalama (Ortala)
                gridView1.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                gridView1.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Devamsızlık bilgileri yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}