// Soru:

//Kullanıcıya rastgele iki sayı ve rastgele bir işlem (Toplama veya Çıkarma) 
//soran bir matematik alıştırma programı yazınız.
//Program, kullanıcının cevabının doğru olup olmadığını kontrol etmelidir.

using System.Diagnostics;

Random rnd = new Random();

int sayi1=rnd.Next(1,101);
int sayi2 = rnd.Next(1, 101);
int islem = rnd.Next(1, 3);

switch (islem)
{
	case 1:
		int toplama = sayi1 + sayi2;
		Console.WriteLine("Rastgele islem toplama:"+ toplama);
		break;
	case 2:
		if (sayi2 > sayi1)
		{
            int cikarma = sayi2 - sayi1;
            Console.WriteLine("Rastgele islem toplama:" + cikarma);
        }
		else
		{
            int cikarma = sayi1 - sayi2;
            Console.WriteLine("Rastgele islem toplama:" + cikarma);
        }
		break;
    default:
		break;
}