using System;
using System.Data;
using System.Data.SqlClient;
using AkilliEgitimOtomasyonu._01_Entities;

namespace AkilliEgitimOtomasyonu._02_DataAccess
{
    public class KullaniciDAL
    {
        // Kullanıcı Giriş Kontrolü
        public Kullanici GirisYap(string tc, string sifre)
        {
            Kullanici bulunanKullanici = null;

            SqlCommand komut = new SqlCommand("SELECT * FROM Tbl_Kullanicilar WHERE TCNo=@p1 AND Sifre=@p2", SqlBaglantisi.Baglanti());
            komut.Parameters.AddWithValue("@p1", tc);
            komut.Parameters.AddWithValue("@p2", sifre);

            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                bulunanKullanici = new Kullanici
                {
                    KullaniciID = Convert.ToInt32(dr["KullaniciID"]),
                    Ad = dr["Ad"].ToString(),
                    Soyad = dr["Soyad"].ToString(),
                    TCNo = dr["TCNo"].ToString(),
                    Rol = dr["Rol"].ToString(),
                    VeliOgrenciID = dr["VeliOgrenciID"] != DBNull.Value ? (int?)Convert.ToInt32(dr["VeliOgrenciID"]) : null
                };
            }
            dr.Close();
            return bulunanKullanici;
        }

        // Öğretmenleri Listeleme (Ders ataması için gerekebilir)
        public DataTable OgretmenleriGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT KullaniciID, Ad + ' ' + Soyad AS AdSoyad FROM Tbl_Kullanicilar WHERE Rol='Ogretmen'", SqlBaglantisi.Baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // Tüm Öğrencileri Listeleme (Öğretmen not girerken seçecek)
        public DataTable OgrencileriGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT KullaniciID, Ad, Soyad, TCNo FROM Tbl_Kullanicilar WHERE Rol='Ogrenci'", SqlBaglantisi.Baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}