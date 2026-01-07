using System;
using System.Diagnostics;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using AkilliEgitimOtomasyonu._02_DataAccess;
using AkilliEgitimOtomasyonu._04_UI.Araclar;

namespace AkilliEgitimOtomasyonu._04_UI
{
    public partial class FrmMateryalListesi : DevExpress.XtraEditors.XtraForm
    {
        MateryalDAL dal = new MateryalDAL();

        public FrmMateryalListesi()
        {
            InitializeComponent();
        }

        private void FrmMateryalListesi_Load(object sender, EventArgs e)
        {
            try
            {
                var dt = dal.MateryalleriGetir();
                gridControl1.DataSource = dt;

                // Veri varsa sütunları düzenle, yoksa hata verme
                if (gridView1.Columns.Count > 0)
                {
                    if (gridView1.Columns["MateryalID"] != null)
                        gridView1.Columns["MateryalID"].Visible = false;

                    if (gridView1.Columns["DosyaYolu"] != null)
                        gridView1.Columns["DosyaYolu"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Materyaller listelenirken veritabanı hatası oluştu:\n" + ex.Message);
            }
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                // Seçili satırın olup olmadığını kontrol et
                if (gridView1.FocusedRowHandle < 0) return;

                var dosyaYoluObj = gridView1.GetFocusedRowCellValue("DosyaYolu");

                if (dosyaYoluObj != null)
                {
                    string yol = dosyaYoluObj.ToString();
                    Process.Start(yol);
                }
            }
            catch (Exception ex)
            {
                MesajAraclari.Hata("Dosya açılamadı. Dosya silinmiş veya taşınmış olabilir.\nHata: " + ex.Message);
            }
        }
    }
}