using System;

namespace AkilliEgitimOtomasyonu._01_Entities
{
    public class ChatGecmisi
    {
        public int ChatID { get; set; }
        public int OgrenciID { get; set; }
        public int? DersID { get; set; }
        public string Soru { get; set; }
        public string Cevap { get; set; }
        public DateTime Tarih { get; set; }
    }
}