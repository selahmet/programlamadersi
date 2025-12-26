//Sınav Hazırlık Sorusu 1: for, Random ve if (Birden Fazla Koşul)
//1 ile 100 arasında 20 adet rastgele sayı üreten ve bu sayılardan hem 
//50'den büyük olanları hem de aynı zamanda çift olanları sayan bir 
//C# programı yazınız. Program, döngü bittikten sonra 
//"Koşulu sağlayan toplam X adet sayı bulundu." mesajını ekrana yazdırmalıdır.


Random rnd=new Random();
int adet = 0;

for (int i=1; i<=20; i++)
{
    int sayi= rnd.Next(1, 101);
    Console.WriteLine($"sayi{i}:" + sayi);
    

    if (sayi > 50 && sayi % 2 == 0) 
    {
        adet++;
    }
    
}

Console.WriteLine("50'den büyük olanları hem de aynı zamanda çift sayılar: " + adet);
Console.ReadKey();
