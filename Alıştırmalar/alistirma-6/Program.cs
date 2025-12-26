//Soru:

//Kullanıcıdan bir genişlik ve bir yükseklik değeri alan ve bu değerlere 
//göre ekrana * (yıldız) karakteri kullanarak bir dikdörtgen çizen programı yazınız.

Console.WriteLine("Genişlik değerini giriniz:");
int genislik=Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Yükseklik değerini giriniz:");
int yukseklik = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= yukseklik ; i++)
{
    for (int j = 1;  j <= genislik;  j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

Console.ReadKey();