namespace AkilliEgitimOtomasyonu._01_Entities
{
    public class Kullanici
    {
        public int KullaniciID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TCNo { get; set; }
        public string Sifre { get; set; }
        public string Rol { get; set; } // 'Ogrenci', 'Ogretmen', 'Veli'
        public int? VeliOgrenciID { get; set; } // Sadece veliler için dolu olur
    }
}