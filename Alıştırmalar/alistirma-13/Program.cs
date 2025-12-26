//Sınav Hazırlık Sorusu 3: while ve Sayaçlar(Koşula Dayalı Döngü)
//Kullanıcıdan sürekli olarak sayılar isteyen ve bu sayıların toplamı 
//100'ü geçtiği anda duran bir C# programı yazınız.



int toplam = 0;

do
{
    Console.WriteLine("Bir sayı giriniz:");
    int sayi=Convert.ToInt32(Console.ReadLine());

    toplam = toplam + sayi;

    Console.WriteLine("Son girdiğiniz sayı ile toplam: " + toplam);

}
while (toplam<=100);

Console.WriteLine("Tebrikler Toplam 100'ü geçti..");

Console.ReadKey();
