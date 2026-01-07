using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Gradient
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._02_DataAccess;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogretmen
{
    public partial class FrmDersProgramiDuzenle : DevExpress.XtraEditors.XtraForm
    {
        DersProgramiDAL dal = new DersProgramiDAL();

        public FrmDersProgramiDuzenle()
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

        private void FrmDersProgramiDuzenle_Load(object sender, EventArgs e)
        {
            ProgramiListele();
        }

        void ProgramiListele()
        {
            gridControl1.DataSource = dal.DersPrograminiGetir();

            // --- GÖRSEL AYARLAR ---

            // ID Gizle
            if (gridView1.Columns["ProgramID"] != null)
                gridView1.Columns["ProgramID"].Visible = false;

            // Saat Değiştirilemesin
            if (gridView1.Columns["Saat"] != null)
            {
                gridView1.Columns["Saat"].OptionsColumn.AllowEdit = false;
                gridView1.Columns["Saat"].AppearanceCell.BackColor = Color.FromArgb(240, 240, 240); // Hafif gri
                gridView1.Columns["Saat"].AppearanceCell.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            }

            // Ortala
            gridView1.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridView1.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            // Temiz Görünüm
            gridView1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            gridControl1.Padding = new Padding(10);

            // Başlık Rengi
            gridView1.Appearance.HeaderPanel.BackColor = Color.FromArgb(52, 73, 94);
            gridView1.Appearance.HeaderPanel.ForeColor = Color.White;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Değişiklikleri Kaydet
                for (int i = 0; i < gridView1.RowCount; i++)
                {
                    int id = Convert.ToInt32(gridView1.GetRowCellValue(i, "ProgramID"));
                    string pzt = gridView1.GetRowCellValue(i, "Pazartesi")?.ToString() ?? "";
                    string sali = gridView1.GetRowCellValue(i, "Sali")?.ToString() ?? "";
                    string cars = gridView1.GetRowCellValue(i, "Carsamba")?.ToString() ?? "";
                    string pers = gridView1.GetRowCellValue(i, "Persembe")?.ToString() ?? "";
                    string cuma = gridView1.GetRowCellValue(i, "Cuma")?.ToString() ?? "";

                    dal.DersProgramiGuncelle(id, pzt, sali, cars, pers, cuma);
                }
                MesajAraclari.Bilgi("Ders programı başarıyla güncellendi ve kaydedildi.");
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }
    }
}