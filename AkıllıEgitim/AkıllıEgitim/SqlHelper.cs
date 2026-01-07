using System;
using System.Data;
using System.Data.SQLite; // SQLite kütüphanesi
using System.IO;

public class SqlHelper
{
    // Veritabanı dosyası projenin çalıştığı klasörde (bin/Debug) oluşacak
    private string dbFile = "Okul.db";
    private string connectionString;

    public SqlHelper()
    {
        connectionString = $"Data Source={dbFile};Version=3;";
        CheckAndCreateDatabase(); // Proje her açıldığında kontrol et
    }

    private void CheckAndCreateDatabase()
    {
        if (!File.Exists(dbFile))
        {
            SQLiteConnection.CreateFile(dbFile);

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                [cite_start]// PDF dosyasındaki tablo yapılarına göre tabloları oluşturuyoruz 
                string sql = @"
                    -- Kullanıcılar Tablosu
                    CREATE TABLE Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT,
                        Sifre TEXT,
                        Rol TEXT
                    );

                    -- PDF Veri Tablosu
                    CREATE TABLE PdfData (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        DersAdi TEXT,
                        PdfYolu TEXT,
                        PdfMetni TEXT,
                        OgretmenId INTEGER
                    );

                    -- Varsayılan Kullanıcıları Ekle (Test için)
                    INSERT INTO Users (KullaniciAdi, Sifre, Rol) VALUES ('ogretmen', '123', 'Ogretmen');
                    INSERT INTO Users (KullaniciAdi, Sifre, Rol) VALUES ('ogrenci', '123', 'Ogrenci');
                    INSERT INTO Users (KullaniciAdi, Sifre, Rol) VALUES ('veli', '123', 'Veli');
                ";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    // Veri Çekmek İçin (SELECT işlemleri)
    public DataTable ExecuteQuery(string query, SQLiteParameter[] parameters = null)
    {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                DataTable dt = new DataTable();
                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
        }
    }

    // Veri Kaydetmek/Silmek İçin (INSERT, UPDATE, DELETE işlemleri)
    public int ExecuteNonQuery(string query, SQLiteParameter[] parameters = null)
    {
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}