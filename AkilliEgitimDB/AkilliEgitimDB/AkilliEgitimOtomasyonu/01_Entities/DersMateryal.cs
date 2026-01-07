using System;

namespace AkilliEgitimOtomasyonu._01_Entities
{
    public class DersMateryal
    {
        public int MateryalID { get; set; }
        public int DersID { get; set; }
        public string DosyaAdi { get; set; }
        public string DosyaYolu { get; set; }
        public string PdfMetin { get; set; } // Yapay zeka için metin hali
        public DateTime YuklemeTarihi { get; set; }
    }
}