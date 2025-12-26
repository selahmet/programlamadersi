using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yz3
{
    class Program
    {
        static void Main(string[] args)
        {
            //switch-case: (Kontrol yapısı): Seçenekler arasında bir seçim
            //yapmanız gerekn durumlarda kullanılır.

            //Kullanıcıdan 2 tamsayı alıp yapılacak işleme göre sonucu veren
            //programı yazalım
            int sayi1, sayi2, secim,toplama,cikarma,carpma,bolme;
            Console.WriteLine("2 sayı girin:");
            sayi1 = Convert.ToInt32(Console.ReadLine());
            sayi2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Toplama --> 1");
            Console.WriteLine("Çıkarma --> 2");
            Console.WriteLine("Çarpma --> 3");
            Console.WriteLine("Bölme --> 4");
            Console.WriteLine("İşlem seçin");
            secim = Convert.ToInt32(Console.ReadLine());

            switch (secim)
            {
                case 1:
                    {
                        toplama = sayi1 + sayi2;
                        Console.WriteLine(toplama);
                        break;
                    }
                case 2:
                    {
                        cikarma = sayi1 - sayi2;
                        Console.WriteLine(cikarma);
                        break;
                    }
                case 3:
                    {
                        carpma = sayi1 * sayi2;
                        Console.WriteLine(carpma);
                        break;
                    }
                case 4:
                    {
                        bolme = sayi1 / sayi2;
                        Console.WriteLine(bolme);
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Lütfen seçeneklerden seçim yapınız !!");
                        break;
                    }
            }

            Console.ReadKey();

        }
    }
}
