// Kullanıcıdan iki tam sayı alan ve bu iki sayı arasındaki sadece çift sayıların toplamını bulan bir C# programı yazınız.

int sayi1,  sayi2;
Console.WriteLine("Lütfen 1. sayıyı giriniz:");
sayi1=Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Lütfen 2. sayıyı giriniz:");
sayi2=Convert.ToInt32(Console.ReadLine());
int toplam = 0;


if (sayi1 < sayi2 )
{
    for ( int i= sayi1; i <=sayi2; i++)

    {
        if(i % 2 == 0)
        {
            toplam = toplam + i;
        }
              
    }
    Console.WriteLine(toplam);
}
else
{
    for (int i = sayi2; i <= sayi1; i++)

    {
        if (i % 2 == 0)
        {
            toplam = toplam + i;
        }

    }
    Console.WriteLine(toplam);
}

Console.ReadKey();
