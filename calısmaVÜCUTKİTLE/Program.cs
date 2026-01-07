using System;

Console.WriteLine("Kaç Adet not gireceksin?");
int notsayisi = Convert.ToInt32(Console.ReadLine());

double Toplamnot = 0;

for (int i = 1; i <= notsayisi; i++)
{
    Console.WriteLine(i + ".notu girin.");
    double not = Convert.ToDouble(Console.ReadLine());

    Toplamnot = Toplamnot + not; 
}

double ortalama = Toplamnot / notsayisi;

Console.WriteLine("Not ortalamanız:" + ortalama);

if (ortalama >= 90)
{
    Console.WriteLine("Harf notunuz: AA");
}
else if(ortalama <90 && ortalama >= 80)
{
    Console.WriteLine("Harf notunuz: BA");
}
else if (ortalama < 80 && ortalama >= 70)
{
    Console.WriteLine("Harf notunuz: BB");
}
else if (ortalama < 70 && ortalama >= 60)
{
    Console.WriteLine("Harf notunuz: CB");
}
else if (ortalama < 60 && ortalama >= 50)
{
    Console.WriteLine("Harf notunuz: CC");
}
else
{
    Console.WriteLine("Harf notunuz: FF");
}

Console.ReadKey();
