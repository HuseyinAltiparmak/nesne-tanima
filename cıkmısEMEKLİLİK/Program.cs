using System;

namespace Emek
{
    class emekilik
    {
        static void Main(string[] args)
        {
            Console.WriteLine("doğum günün:");
            int DogumGün = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("doğum ayın:");
            int Dogumayi = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Doğum yılın:");
            int DogumYılı = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("işe başlama günün::");
            int IsBaslangıcGun = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("İşe başlangıç ayın:");
            int IsBaslangıcAy = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("İşe başlangıç yılın:");
            int IsBaslangıcYıl = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("1:ERKEK");
            Console.WriteLine("2:KADIN");
            Console.WriteLine("Cinsiyetinizi girin");

            string cinsiyet = Console.ReadLine();

            int GerekliYas;
            int GerekliYıl;

            if (cinsiyet == "1")
            {
                GerekliYas = 65;
                GerekliYıl = 25;
            }
            else (cinsiyet == "2")
                    {
                GerekliYas = 60;
                GerekliYıl = 20;
            }

            int SigortaEnErkenYıl = IsBaslangıcYıl + GerekliYıl;
            int YasEnErkenYıl = DogumYılı + GerekliYas;

            int EnErkenEmeklilikYıl = Math.Max(SigortaEnErkenYıl, YasEnErkenYıl);
            int EnErkenEmeklilikYas = EnErkenEmeklilikYıl - DogumYılı;
            Console.WriteLine("yılın:" + EnErkenEmeklilikYıl);
            Console.WriteLine("yasın:" + EnErkenEmeklilikYas);
        }
    }
}