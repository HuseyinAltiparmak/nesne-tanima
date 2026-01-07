using System;
using System.Data;
using System.Data.SqlClient;
using AkilliEgitimOtomasyonu._01_Entities;

namespace AkilliEgitimOtomasyonu._02_DataAccess
{
    public class EgitimDAL
    {
        // --- NOT İŞLEMLERİ ---

        // Öğrencinin Kendi Notlarını Listelemesi
        public DataTable OgrenciNotlariniGetir(int ogrenciID)
        {
            // Ders isimleriyle birlikte notları çeker
            string sorgu = @"SELECT D.DersAdi, N.Sinav1, N.Sinav2, N.Ortalama 
                             FROM Tbl_Notlar N
                             INNER JOIN Tbl_Dersler D ON N.DersID = D.DersID
                             WHERE N.OgrenciID = @p1";

            SqlCommand komut = new SqlCommand(sorgu, SqlBaglantisi.Baglanti());
            komut.Parameters.AddWithValue("@p1", ogrenciID);

            SqlDataAdapter da = new SqlDataAdapter(komut);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // Öğretmenin Not Eklemesi veya Güncellemesi
        public void NotEkleGuncelle(NotBilgisi not)
        {
            // Önce bu öğrencinin bu dersten notu var mı kontrol et
            SqlCommand kontrol = new SqlCommand("SELECT Count(*) FROM Tbl_Notlar WHERE OgrenciID=@p1 AND DersID=@p2", SqlBaglantisi.Baglanti());
            kontrol.Parameters.AddWithValue("@p1", not.OgrenciID);
            kontrol.Parameters.AddWithValue("@p2", not.DersID);
            int kayitSayisi = Convert.ToInt32(kontrol.ExecuteScalar());

            if (kayitSayisi > 0)
            {
                // Güncelleme
                SqlCommand guncelle = new SqlCommand("UPDATE Tbl_Notlar SET Sinav1=@s1, Sinav2=@s2, Ortalama=@ort WHERE OgrenciID=@p1 AND DersID=@p2", SqlBaglantisi.Baglanti());
                guncelle.Parameters.AddWithValue("@p1", not.OgrenciID);
                guncelle.Parameters.AddWithValue("@p2", not.DersID);
                guncelle.Parameters.AddWithValue("@s1", not.Sinav1);
                guncelle.Parameters.AddWithValue("@s2", not.Sinav2);
                guncelle.Parameters.AddWithValue("@ort", not.Ortalama);
                guncelle.ExecuteNonQuery();
            }
            else
            {
                // Ekleme
                SqlCommand ekle = new SqlCommand("INSERT INTO Tbl_Notlar (OgrenciID, DersID, Sinav1, Sinav2, Ortalama) VALUES (@p1, @p2, @s1, @s2, @ort)", SqlBaglantisi.Baglanti());
                ekle.Parameters.AddWithValue("@p1", not.OgrenciID);
                ekle.Parameters.AddWithValue("@p2", not.DersID);
                ekle.Parameters.AddWithValue("@s1", not.Sinav1);
                ekle.Parameters.AddWithValue("@s2", not.Sinav2);
                ekle.Parameters.AddWithValue("@ort", not.Ortalama);
                ekle.ExecuteNonQuery();
            }
        }

        // --- DEVAMSIZLIK İŞLEMLERİ ---

        public void DevamsizlikEkle(Devamsizlik dv)
        {
            SqlCommand komut = new SqlCommand("INSERT INTO Tbl_Devamsizlik (OgrenciID, Tarih, Durum, Aciklama) VALUES (@p1, @p2, @p3, @p4)", SqlBaglantisi.Baglanti());
            komut.Parameters.AddWithValue("@p1", dv.OgrenciID);
            komut.Parameters.AddWithValue("@p2", dv.Tarih);
            komut.Parameters.AddWithValue("@p3", dv.Durum);
            komut.Parameters.AddWithValue("@p4", dv.Aciklama);
            komut.ExecuteNonQuery();
        }

        public DataTable DevamsizlikListele(int ogrenciID)
        {
            SqlCommand komut = new SqlCommand("SELECT Tarih, Durum, Aciklama FROM Tbl_Devamsizlik WHERE OgrenciID=@p1 ORDER BY Tarih DESC", SqlBaglantisi.Baglanti());
            komut.Parameters.AddWithValue("@p1", ogrenciID);

            SqlDataAdapter da = new SqlDataAdapter(komut);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // Dersleri Listele (Dropdownlar için)
        public DataTable DersleriGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT DersID, DersAdi FROM Tbl_Dersler", SqlBaglantisi.Baglanti());
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}