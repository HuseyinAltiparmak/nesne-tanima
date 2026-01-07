using System;
using System.Collections;
using System.Runtime.ConstrainedExecution;
class Carsellmananger
{

    static void Main(String[] args)
    {
        Console.Write(" Eklenecek Araç Sayısını yazınız:");
        int aracsay = int.Parse(Console.ReadLine());
        for (int i = 0; i < aracsay; i++)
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
            Console.WriteLine("\n--- MENÜ ---");
            Console.WriteLine("1. Tüm araçları listele");
                Console.WriteLine("2. En avantajlı aracı göster");
                Console.WriteLine("3. Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    ListAllCars();
                    break;
                case "2":
                    FindBestCar();
                    break;
                case "3":
                    Console.WriteLine("Program sonlandırılıyor...");
                    return;

            }
        }
    }
    static ArrayList Cars = new ArrayList();
    static void AddCar(Car car)
    { Cars.Add(car); }
    static void ListAllCars()
    {
        Console.WriteLine("\nTüm Araçlar Listeleniyor...");
        foreach (Car car in Cars)
        { Console.WriteLine($"Adı: {car.Name}--Modeli: {car.Model}--Kilometresi: {car.Kilometer}--İlk Fiyat: {car.FirstPrice}--Yakıt Tipi: {car.FuelType}--Kullanıcı Sayısı: {car.OwnerCount}--Satış Fiyatı: {car.SalePrice}--Durumu: {car.Status}"); }
    }
    static void FindBestCar()
    {
        Car bestcar = (Car)Cars[0];
        foreach (Car car in Cars)
        {
            if (car.SalePrice < bestcar.SalePrice) { bestcar = car; }
        }
        Console.WriteLine($"En iyi araç:{bestcar.Name}");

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
            return 0.8;
        else if (Kilometer < 20000)
            return 0.6;
        else if (Kilometer < 50000)
            return 0.4;
        else
            return 0.2;
    }
    public double getModelStatus(int Model)
    {
        int year = DateTime.Now.Year;
        int carAge = year - Model;
        if (carAge < 3)
            return 0.8;
        else if (carAge < 5)
            return 0.6;
        else if (carAge < 10)
            return 0.4;
        else
            return 0.2;
    }
    public double    getSalePrice(double ModelStatus, double Kilometertatus, float FirstPrice, String FuelType)
    {
        SalePrice = (ModelStatus * 1000 + KilometerStatus * 2000 + FirstPrice);
        if (FuelType.ToLower() == "petrol") { SalePrice -= SalePrice * 0.05; }
        else if (FuelType.ToLower() == "diesel") { SalePrice -= SalePrice * 0.07; }
        return SalePrice;
    }
    public String getStatus(double SalePrice, int OwnerCount)
    {
        if (SalePrice > 75000 && OwnerCount > 3) { return "Satış Zaman Alabilir"; }
        else { return "Satış İçin Uygun"; }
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