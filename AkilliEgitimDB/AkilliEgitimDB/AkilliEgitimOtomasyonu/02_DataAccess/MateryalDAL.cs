using System.Data;
using System.Data.SqlClient;
using AkilliEgitimOtomasyonu._01_Entities;

namespace AkilliEgitimOtomasyonu._02_DataAccess
{
    public class MateryalDAL
    {
        // PDF Bilgisini ve Metnini Kaydetme
        public void MateryalEkle(DersMateryal mat)
        {
            string sorgu = "INSERT INTO Tbl_DersMateryalleri (DersID, DosyaAdi, DosyaYolu, PdfMetin, YuklemeTarihi) VALUES (@p1, @p2, @p3, @p4, @p5)";

            SqlCommand komut = new SqlCommand(sorgu, SqlBaglantisi.Baglanti());
            komut.Parameters.AddWithValue("@p1", mat.DersID);
            komut.Parameters.AddWithValue("@p2", mat.DosyaAdi);
            komut.Parameters.AddWithValue("@p3", mat.DosyaYolu);
            komut.Parameters.AddWithValue("@p4", mat.PdfMetin);
            komut.Parameters.AddWithValue("@p5", mat.YuklemeTarihi);

            komut.ExecuteNonQuery();
        }

        // Chatbot için dersin içeriğini getirme
        public string DersMetniniGetir(int dersID)
        {
            string birlesikMetin = "";
            SqlCommand komut = new SqlCommand("SELECT PdfMetin FROM Tbl_DersMateryalleri WHERE DersID=@p1", SqlBaglantisi.Baglanti());
            komut.Parameters.AddWithValue("@p1", dersID);

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                birlesikMetin += dr["PdfMetin"].ToString() + " ";
            }
            dr.Close();

            return birlesikMetin;
        }

        // --- EKSİK OLAN KISIM BURASIYDI, ARTIK TAMAM ---
        // Tüm Materyalleri Listeleme
        public DataTable MateryalleriGetir()
        {
            // Eğer Tbl_Dersler tablosuyla Join yaparken hata alıyorsan tablo adlarını kontrol etmelisin.
            string sorgu = @"SELECT M.MateryalID, D.DersAdi, M.DosyaAdi, M.DosyaYolu, M.YuklemeTarihi 
                             FROM Tbl_DersMateryalleri M 
                             INNER JOIN Tbl_Dersler D ON M.DersID = D.DersID
                             ORDER BY M.YuklemeTarihi DESC";

            SqlDataAdapter da = new SqlDataAdapter(sorgu, SqlBaglantisi.Baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}