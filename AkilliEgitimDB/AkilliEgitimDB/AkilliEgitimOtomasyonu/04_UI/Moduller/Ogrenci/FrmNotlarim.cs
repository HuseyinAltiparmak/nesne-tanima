using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Gradient
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._02_DataAccess;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogrenci
{
    public partial class FrmNotlarim : DevExpress.XtraEditors.XtraForm
    {
        EgitimDAL dal = new EgitimDAL();

        public FrmNotlarim()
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
        }

        private void FrmNotlarim_Load(object sender, EventArgs e)
        {
            try
            {
                int ogrenciId = Program.AktifKullanici.KullaniciID;
                gridControl1.DataSource = dal.OgrenciNotlariniGetir(ogrenciId);

                // --- TABLO MAKYAJI ---

                // 1. Kenarlıkları Kaldır
                gridView1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                gridControl1.Padding = new Padding(10);

                // 2. Renkler
                gridView1.Appearance.Empty.BackColor = Color.Transparent;
                gridView1.Appearance.Row.BackColor = Color.White;
                gridView1.Appearance.EvenRow.BackColor = Color.FromArgb(245, 245, 245);

                // 3. Başlık Stili
                gridView1.Appearance.HeaderPanel.BackColor = Color.FromArgb(52, 73, 94);
                gridView1.Appearance.HeaderPanel.ForeColor = Color.White;

                // 4. Hizalama
                gridView1.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                gridView1.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Notlar listelenirken hata oluştu: " + ex.Message);
            }
        }
    }
}