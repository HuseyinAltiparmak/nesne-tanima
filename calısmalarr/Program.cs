using System;
namespace emeklilik
{
    class emekliliks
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

            string secim = Console.ReadLine();

            int GerekliYas;
            int GerekliSure;

            if (secim == "1")
            {
                GerekliSure = 25;
                GerekliYas = 65;
            }
            else
            {
                GerekliSure = 20;
                GerekliYas = 60;
            }
            int YasaGoreEnErkenEmeklilikYılı = DogumYılı + GerekliYas;
            int SıgoratyaGoreEnErkenEmeklilikYılı = IsBaslangıcYıl + GerekliSure;

            int EnErkenEmeklilikYılı = Math.Max(YasaGoreEnErkenEmeklilikYılı, SıgoratyaGoreEnErkenEmeklilikYılı);
            int EnErkenEmeklilikYası = EnErkenEmeklilikYılı - DogumYılı;
            Console.WriteLine("YIL:" + EnErkenEmeklilikYılı);
            Console.WriteLine("YAS:" + EnErkenEmeklilikYası);
        }
    }
}