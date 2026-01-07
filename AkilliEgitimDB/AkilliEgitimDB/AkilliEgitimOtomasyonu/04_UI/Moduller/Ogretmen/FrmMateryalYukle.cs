using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D; // Gradient
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._02_DataAccess;
using AkilliEgitimOtomasyonu._03_Business;
using AkilliEgitimOtomasyonu._01_Entities;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

namespace AkilliEgitimOtomasyonu._04_UI.Moduller.Ogretmen
{
    public partial class FrmMateryalYukle : DevExpress.XtraEditors.XtraForm
    {
        EgitimDAL egitimDAL = new EgitimDAL();
        MateryalDAL materyalDAL = new MateryalDAL();
        PdfYoneticisi pdfYoneticisi = new PdfYoneticisi();

        public FrmMateryalYukle()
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

        private void FrmMateryalYukle_Load(object sender, EventArgs e)
        {
            try
            {
                lkpDersler.Properties.DataSource = egitimDAL.DersleriGetir();
                lkpDersler.Properties.DisplayMember = "DersAdi";
                lkpDersler.Properties.ValueMember = "DersID";
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Dersler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void txtDosyaYolu_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Ders Materyali (PDF) Seçiniz";
                ofd.Filter = "PDF Dosyaları (*.pdf)|*.pdf";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtDosyaYolu.Text = ofd.FileName;
                }
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (lkpDersler.EditValue == null)
            {
                MesajAraclari.Uyari("Lütfen bir ders seçiniz!");
                return;
            }

            if (string.IsNullOrEmpty(txtDosyaYolu.Text))
            {
                MesajAraclari.Uyari("Lütfen bir PDF dosyası seçiniz!");
                return;
            }

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // PDF Metnini Çıkar
                string cikarilanMetin = pdfYoneticisi.PdfMetinCikar(txtDosyaYolu.Text);

                if (string.IsNullOrEmpty(cikarilanMetin) || cikarilanMetin.StartsWith("Hata"))
                {
                    MesajAraclari.Hata("PDF okunurken hata oluştu veya içerik boş.");
                    return;
                }

                // Entity Hazırla
                DersMateryal yeniMateryal = new DersMateryal();
                yeniMateryal.DersID = Convert.ToInt32(lkpDersler.EditValue);
                yeniMateryal.DosyaAdi = Path.GetFileName(txtDosyaYolu.Text);
                yeniMateryal.DosyaYolu = txtDosyaYolu.Text;
                yeniMateryal.PdfMetin = cikarilanMetin;
                yeniMateryal.YuklemeTarihi = DateTime.Now;

                // Kaydet
                materyalDAL.MateryalEkle(yeniMateryal);

                Cursor.Current = Cursors.Default;
                MesajAraclari.Bilgi("Materyal başarıyla yüklendi ve yapay zeka için analiz edildi.");

                txtDosyaYolu.Text = "";
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                MesajAraclari.Hata("Kaydetme hatası: " + ex.Message);
            }
        }
    }
}