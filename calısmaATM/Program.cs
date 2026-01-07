using System;

namespace BankaAtm
{
    class ATM
    {
        static void Main(string [] args)
        {
            double bakiye = 1000;
            bool calısıyor = true;

            while (calısıyor)
            {
                Console.WriteLine(" ATM'ye Hoş Geldiniz");
                Console.WriteLine("1: Bakiye Görüntüle");
                Console.WriteLine("2: Para Yatırma");
                Console.WriteLine("3: Para Çekme");
                Console.WriteLine("4: Çıkış");
                Console.Write("Lütfen bir işlem seçin (1-4): ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        Console.WriteLine("Mevcut bakiyeniz:" + bakiye);
                        break;


                    case "2":
                        Console.WriteLine("yatrımak isteidiğiniz tutarı giriniz");
                        double YatırılanTutar = Convert.ToDouble(Console.ReadLine());

                        if (YatırılanTutar > 0)
                        {
                            bakiye = bakiye + YatırılanTutar;
                            Console.WriteLine("yeni bakiyeniz:" + bakiye);
                        }
                        else
                        {
                            Console.WriteLine("pozitif bir değer girin");
                        }
                        break;

                    case "3":
                        Console.WriteLine("çekmek isteiğiniz tutarı girin:");
                        double cekilentutar = Convert.ToDouble(Console.ReadLine());

                        if (cekilentutar < 0)
                        {
                            Console.WriteLine("lütfen pozitif bir değer girin!");
                        }
                        else if (cekilentutar > bakiye)
                        {
                            Console.WriteLine("bu kadar paran yok çekilebilir max para =" + bakiye);
                        }
                        else { 
                            bakiye = bakiye - cekilentutar;
                        Console.WriteLine("yeni bakiyeniz:" + bakiye);
                             }
                break;

                      case "4":
                    Console.WriteLine("Çıkış yapılıyor...");
                    calısıyor = false;
                        break;
                default:
                    Console.WriteLine("geçersiz lütfen 1-4 arası işlem seçin");
                    break;
                }
            }
                Console.ReadKey();
        }
       }
}