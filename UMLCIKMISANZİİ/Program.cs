using System;
using System.Collections;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

class CarSalesManager { 

    static void Main(string[] args)
    {
        Console.WriteLine("kaç araç giricen?");
        int aracSay = Convert.ToInt32(Console.ReadLine());

        for(int i = 0; i < aracSay; i++)
        {
            Console.WriteLine($"\n{i + 1}. Araç Yazılıyor...");
            Console.Write("Aracın Adını Giriniz: ");
            string ad = Console.ReadLine();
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
            Console.WriteLine("1:TÜM ARAÇLARI LİSTELE.");
            Console.WriteLine("2:EN AVANTAJLI ARACI LİSTELE.");
            Console.WriteLine("3:ÇIKIŞ");
            string secim = Convert.ToString(Console.ReadLine());

            switch (secim)
            {
                case "1":
                    ListAllCars;
                    break;
                case "2":
                    FindBestCar;
                    break;
                case "3":
                    Console.WriteLine("program kapatılıyor");
                    return;
            }
        }
    }
}  













    
class Car
{
    public string Name;
    public int Model;
    public int Kilometer;
    public float FirstPrice;
    public string FuelType;
    public int OwnerCount;
    public double KilometerStatus;
    public double ModelStatus;
    public double SalePrice;
    public string Status;

    public double getKilometerStatus(int Kilometer)
    {
        if (Kilometer < 10000)
        { return 0.8; }
        else if (Kilometer < 20000)
        { return 0.6; }
        else if (Kilometer < 50000)
        { return 0.4; }
        else
        { return 0.2; }
    }
    public double getModelStatus(int Model)
    {
        if( Model - 2025 < 3)
        { return 0.8; }
        else if( Model - 2025 < 5)
        { return 0.6; }
        else if( Model - 2025 < 10) 
        { return 0.4; }
        else 
        { return 0.2; }
    }
    public double getSalePrice(double KilometerStatus, double ModelStatus, float FirstPrice, string FuelType)
    {
        SalePrice = (ModelStatus * 1000 + KilometerStatus * 2000 + FirstPrice);
        if(FuelType == "Petrol")
        {
            SalePrice = SalePrice - SalePrice * 0.05;
        }
        else if(FuelType == "Diesel")
        {
            SalePrice = SalePrice - SalePrice * 0.07;
        }
        return SalePrice;
    }
    public String getStatus(double SalePrice,int OwnerCount)
    {
       if(SalePrice>75000 && OwnerCount > 3)
        {
            Console.WriteLine("satış zaman alır");
        }
       else
        {
            Console.WriteLine("satışa uygun");
        }
    }
    public Car(string Name, int Model, int Kilometer, float FirstPrice, string FuelType, int OwnerCount)
    {
        this.Name = Name;
        this.Model = Model;
        this.Kilometer = Kilometer;
        this.FirstPrice = FirstPrice;
        this.FuelType = FuelType;
        this.OwnerCount = OwnerCount;
        this.ModelStatus = getModelStatus(Model);
        this.KilometerStatus = getKilometerStatus(Kilometer);
        this.SalePrice = getSalePrice(ModelStatus, KilometerStatus, FirstPrice, FuelType);
        this.Status = getStatus(SalePrice, OwnerCount);
    }
}

