using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Gradient
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._02_DataAccess;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Veli
{
    public partial class FrmOgrenciNotlari : DevExpress.XtraEditors.XtraForm
    {
        EgitimDAL dal = new EgitimDAL();

        public FrmOgrenciNotlari()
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

        private void FrmOgrenciNotlari_Load(object sender, EventArgs e)
        {
            try
            {
                if (Program.AktifKullanici.VeliOgrenciID != null && Program.AktifKullanici.VeliOgrenciID > 0)
                {
                    int cocukID = Program.AktifKullanici.VeliOgrenciID.Value;
                    gridControl1.DataSource = dal.OgrenciNotlariniGetir(cocukID);

                    // --- TABLO MAKYAJI ---
                    gridView1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
                    gridControl1.Padding = new Padding(10);

                    gridView1.Appearance.Empty.BackColor = Color.Transparent;
                    gridView1.Appearance.Row.BackColor = Color.White;
                    gridView1.Appearance.EvenRow.BackColor = Color.FromArgb(245, 245, 245);

                    gridView1.Appearance.HeaderPanel.BackColor = Color.FromArgb(52, 73, 94);
                    gridView1.Appearance.HeaderPanel.ForeColor = Color.White;

                    gridView1.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                    gridView1.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                }
                else
                {
                    MesajAraclari.Hata("Sisteme kayıtlı bir öğrenciniz bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Veriler getirilirken hata oluştu: " + ex.Message);
            }
        }
    }
}