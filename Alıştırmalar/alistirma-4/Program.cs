// Soru:

//1 ile 100 arasında rastgele 10 adet sayı üreten ve bu sayılardan sadece tek olanları ekrana yazdıran bir c# programı yazınız.

Random rnd = new Random();


for (int i=1; i <= 10; i++)

{
    int sayi = rnd.Next(1, 101);

    if (sayi % 2 == 1)
    {
        Console.WriteLine($"sayi{i}= "+ sayi);
    }
    
}
Console.ReadKey();