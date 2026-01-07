using System;

namespace AkilliEgitimOtomasyonu._01_Entities
{
    public class Devamsizlik
    {
        public int DevamsizlikID { get; set; }
        public int OgrenciID { get; set; }
        public DateTime Tarih { get; set; }
        public bool Durum { get; set; } // True: Var, False: Yok
        public string Aciklama { get; set; }
    }
}