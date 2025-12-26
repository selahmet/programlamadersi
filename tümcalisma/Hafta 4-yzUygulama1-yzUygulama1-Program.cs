using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yzUygulama1
{
    class Program
    {
        static void Main(string[] args)
        {
            string ad;
            string soyad;
            string bolum;
            Console.WriteLine("Adınızı girin:");
            ad = Console.ReadLine();
            Console.WriteLine("Soyadınızı girin:");
            soyad = Console.ReadLine();
            Console.WriteLine("Bölümünüz:");
            bolum = Console.ReadLine();
            Console.WriteLine("Merhaba {0} {1} {2}", ad, soyad, bolum);
            Console.ReadKey();
        }
    }
}
