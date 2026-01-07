using System;
using System.Collections;

class CarSallesMananger
{
    static void Main(string[] args)
    {
        Console.WriteLine("eklenecek araç sasıı girin:");
        int aracsay = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i < aracsay; i++)
        {
            Console.WriteLine("Arac adını gir:");
            string ad = Convert.ToString(Console.ReadLine());
            Console.Write("Aracın Modelini Giriniz: ");
            int model = Convert.ToInt32(Console.ReadLine());
            Console.Write("Aracın Kilometresini Giriniz: ");
            int kilometre = Convert.ToInt32(Console.ReadLine());
            Console.Write("Aracın İlk Fiyatını Giriniz: ");
            float ilkfiyat = float.Parse(Console.ReadLine());
            Console.Write("Aracın Yakıt Tipini Giriniz (Petrol, Diesel, Electric): ");
            string yakittip = Console.ReadLine();
            Console.Write("Aracın Kaç Kişinin Kullandığını Giriniz: ");
            int kullanicisayi = Convert.ToInt32(Console.ReadLine());
            Car newcar = new Car(ad, model, kilometre, ilkfiyat, yakittip, kullanicisayi);
            AddCar(newcar);
        }
        while (true)
        {
            Console.WriteLine("MENÜ");
            Console.WriteLine("1:Araç listele");
            Console.WriteLine("2:En avantajlı hangisi?");
            Console.WriteLine("3:Çıkış");
            string secim = Convert.ToString(Console.ReadLine());


            switch (secim)
            {
                case "1":
                    ListAllCars;
                    break;
                case "2":
                    ListBestCars;
                    break;
                case "3":
                    Console.WriteLine("program kapanıyor...");
                    return;
            }
        }
    }
    static CarSallesMananger = new ArrayList();



















    class car {
        public string Name;
        public int Model;
        public int Kilometer;
        public float FirsPrice;
        public string FuelType;
        public int OwnerCount;
        public double KilometerStatus;
        public double ModelStatus;
        public double SalePrice;
        public string Status;

        public double getKilometerstatus(int Kilometer)
        {
            if (Kilometer < 10000)
                return 0.8;
            else if (Kilometer < 20000)
                return 0.6;
            else
                return 0.4;
        }
        public double getModelStatus(int Model)
        {
            int CarAge = Model - 2025;
            if (CarAge < 3)
                return 0.8;
            else if (CarAge < 5)
                return 0.6;
            else
                return 0.4;
        }
        public double getSalePrice(double getModelStatus, double getKılometerStatus, float FirstPrice, string FuelType)
        {
            double getSalePricePrice = (ModelStatus * 1000 + KilometerStatus * 2000 + FirstPrice);
            if (FuelType == "Petrol")
            {
                SalePrice = SalePrice - SalePrice * 0.05;
            }
            else if (FuelType == "Diesel")
            {
                SalePrice = SalePrice - SalePrice * 0.07;
            }
            return SalePrice;
        }
        public string getStatus(double getSalePrice, int OwnerCount)
        {
            if (SalePrice > 75000 && OwnerCount > 3)
            {
                Console.WriteLine("satış zaman alabilir");
            }
            else
            {
                Console.WriteLine("satışa uygun");
            }
        }
        public car(string Name, int Model, int Kilometer, float FirstPrice, string FuelType, int OwnerCount)
        {
            this.Name = Name;
            this.Model = Model;
            this.Kilometer = Kilometer;
            this.FirstPrice = FirstPrice;
            this.FuelType = FuelType;
            this.OwnerCount = OwnerCount;
            this.KilometerStatus = getKilometerStatus(Kilometer);


        }
    }
}