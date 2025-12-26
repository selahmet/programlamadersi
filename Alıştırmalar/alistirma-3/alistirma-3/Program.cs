// Soru:

// Kullanıcıdan bir ay numarası (1-12) isteyen ve bu ayın hangi mevsimde olduğunu söyleyen bir "Mevsim Bulucu" programı yazınız.

// Program, kullanıcı 0 (sıfır) tuşlayana kadar tekrar tekrar yeni ay numarası istemeye devam etmelidir.

using System.Diagnostics;

Console.WriteLine("12 ayı dikkate alarak 1-12 arası bir sayı giriniz: ");

int sayi=Convert.ToInt32(Console.ReadLine());

while(sayi>0) 
{
    switch (sayi)
    {
        case 1:
		    Console.WriteLine("Kış Mevsimi");

		    break;

        case 2:
            Console.WriteLine("Kış Mevsimi");

            break;
        case 3:
            Console.WriteLine("İlkbahar Mevsimi");

            break;
        case 4:
            Console.WriteLine("İlkbahar Mevsimi");

            break;

        case 5:
            Console.WriteLine("İlkbahar Mevsimi");

            break;
        case 6:
            Console.WriteLine("Yaz Mevsimi");

            break;
        case 7:
            Console.WriteLine("Yaz Mevsimi");

            break;

        case 8:
            Console.WriteLine("Yaz Mevsimi");

            break;
        case 9:
            Console.WriteLine("Sonbahar Mevsimi");

            break;
        case 10:
            Console.WriteLine("Sonbahar Mevsimi");

            break;

        case 11:
            Console.WriteLine("Sonbahar Mevsimi");

            break;
        case 12:
            Console.WriteLine("Kış Mevsimi");

            break;

        default:
            Console.WriteLine("Yanlış sayı girdiniz yeniden deneyin");
            break ;
    }
    sayi = Convert.ToInt32(Console.ReadLine());
}
if (sayi == 0)
{ Console.WriteLine("Elveda"); };

Console.ReadKey();