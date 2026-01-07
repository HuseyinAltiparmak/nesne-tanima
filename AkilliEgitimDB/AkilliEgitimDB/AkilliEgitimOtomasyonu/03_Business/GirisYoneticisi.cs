using AkilliEgitimOtomasyonu._01_Entities;
using AkilliEgitimOtomasyonu._02_DataAccess;
using System;

namespace AkilliEgitimOtomasyonu._03_Business
{
    public class GirisYoneticisi
    {
        KullaniciDAL kDal = new KullaniciDAL();

        public Kullanici KullaniciGiris(string tc, string sifre)
        {
            // Basit doğrulama: Alanlar boş mu?
            if (string.IsNullOrEmpty(tc) || string.IsNullOrEmpty(sifre))
            {
                throw new System.Exception("Lütfen TC ve Şifre alanlarını doldurunuz.");
            }

            // Veritabanından kontrol et
            Kullanici user = kDal.GirisYap(tc, sifre);

            if (user == null)
            {
                throw new System.Exception("Hatalı TC Kimlik No veya Şifre!");
            }

            return user;
        }

        internal Kullanici KullaniciGiris(ReadOnlySpan<char> readOnlySpan, string v)
        {
            throw new NotImplementedException();
        }
    }
}