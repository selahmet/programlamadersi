using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yz1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Kullanıcı tarafından girilen 3 farklı sayıdan en büyüğünü bulan prıogramın
            //kodlarını oluşturalım

            int sayi1,sayi2,sayi3;

            Console.WriteLine("1. sayıyı girin:");
            sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("2. sayıyı girin:");
            sayi2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("3. sayıyı girin:");
            sayi3 = Convert.ToInt32(Console.ReadLine());

            if (sayi1>sayi2 && sayi1>sayi3)
            {
                Console.WriteLine("1. sayı en büyüktür");

            }
            else if (sayi2>sayi1 && sayi2>sayi3)
            {
                Console.WriteLine("2. sayı en büyüktür");
            }
            else
            {
                Console.WriteLine("3. sayı en büyüktür");
            }

            Console.ReadKey();

        }
    }
}
