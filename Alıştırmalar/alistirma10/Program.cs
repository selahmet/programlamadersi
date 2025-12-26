//Soru:

//1 ile 100 arasında rastgele bir sayı tutan
//ve kullanıcının bu sayıyı bulması için sadece 
//5 tahmin hakkı olan bir C# programı yazınız.

Console.WriteLine("Sistem 1-100 arasında rastgele bir sayı tutar.Siz bunu 5 seferde tahmin edeceksiniz.");

Random rnd = new Random();
int sayi = rnd.Next(1,101);

Console.WriteLine("Tutmuş olduğum sayıyı tahmin ediniz:");
int tahmin=Convert.ToInt32(Console.ReadLine());
int tahminsayi = 5;
do
{
    if (tahmin == sayi)
    {
        Console.WriteLine("Tebrikler doğru tahmin ettiniz.");
        break;
    }
    else
    {
        Console.WriteLine("Yanlış tahmin tekrar deneyiniz:");
        tahmin = Convert.ToInt32(Console.ReadLine());
    }
    tahminsayi--;
    Console.WriteLine("Kalan tahmin hakkınız: "+tahminsayi);
}
while (tahminsayi>0);
Console.WriteLine("Oyunu kaybettiniz...");