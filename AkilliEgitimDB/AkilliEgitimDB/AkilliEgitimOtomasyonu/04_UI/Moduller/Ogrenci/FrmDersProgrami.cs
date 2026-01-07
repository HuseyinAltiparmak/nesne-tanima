using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Gradient için
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._02_DataAccess;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogrenci
{
    public partial class FrmDersProgrami : DevExpress.XtraEditors.XtraForm
    {
        DersProgramiDAL dal = new DersProgramiDAL();

        public FrmDersProgrami()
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

        private void FrmDersProgrami_Load(object sender, EventArgs e)
        {
            try
            {
                // Veriyi çek
                gridControl1.DataSource = dal.DersPrograminiGetir();

                // --- GÖRSEL İYİLEŞTİRMELER ---

                // 1. Gereksiz sütunu gizle
                if (gridView1.Columns["ProgramID"] != null)
                    gridView1.Columns["ProgramID"].Visible = false;

                // 2. Ortala
                gridView1.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                gridView1.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                // 3. Grid Kenarlıklarını Kaldır (Daha temiz görünür)
                gridView1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                gridControl1.Padding = new Padding(10); // Kenarlardan biraz boşluk bırak

                // 4. Renk Ayarları (Gridin içi beyaz/gri, dışı koyu olsun)
                gridView1.Appearance.Empty.BackColor = Color.Transparent;
                gridView1.Appearance.Row.BackColor = Color.White;
                gridView1.Appearance.EvenRow.BackColor = Color.FromArgb(245, 245, 245); // Hafif gri

                // 5. Başlık Satırını Özelleştir
                gridView1.Appearance.HeaderPanel.BackColor = Color.FromArgb(52, 73, 94);
                gridView1.Appearance.HeaderPanel.ForeColor = Color.White; // Başlık yazısı beyaz olsun
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Ders programı yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}