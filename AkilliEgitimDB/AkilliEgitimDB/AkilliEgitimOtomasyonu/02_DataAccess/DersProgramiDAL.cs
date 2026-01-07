using System.Data;
using System.Data.SqlClient;
using AkilliEgitimOtomasyonu._01_Entities;

namespace AkilliEgitimOtomasyonu._02_DataAccess
{
    public class DersProgramiDAL
    {
        // Ders programını listele
        public DataTable DersPrograminiGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Tbl_DersProgrami ORDER BY ProgramID ASC", SqlBaglantisi.Baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // Ders programını güncelle (Öğretmen için)
        public void DersProgramiGuncelle(int id, string pazartesi, string sali, string carsamba, string persembe, string cuma)
        {
            string sorgu = "UPDATE Tbl_DersProgrami SET Pazartesi=@p1, Sali=@p2, Carsamba=@p3, Persembe=@p4, Cuma=@p5 WHERE ProgramID=@p6";

            SqlCommand komut = new SqlCommand(sorgu, SqlBaglantisi.Baglanti());
            komut.Parameters.AddWithValue("@p1", pazartesi);
            komut.Parameters.AddWithValue("@p2", sali);
            komut.Parameters.AddWithValue("@p3", carsamba);
            komut.Parameters.AddWithValue("@p4", persembe);
            komut.Parameters.AddWithValue("@p5", cuma);
            komut.Parameters.AddWithValue("@p6", id);

            komut.ExecuteNonQuery();
        }
    }
}