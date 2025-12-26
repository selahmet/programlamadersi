using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yz2
{
    class Program
    {
        static void Main(string[] args)
        {
            //Girilen 5 farklı tamsayıdan en büyüğünü bulan programın kodlarını oluşturalım
            int sayi1, sayi2, sayi3, sayi4, sayi5;
            Console.WriteLine("5 sayı girin:");
            sayi1=Convert.ToInt32(Console.ReadLine());
            sayi2 = Convert.ToInt32(Console.ReadLine());
            sayi3=Convert.ToInt32(Console.ReadLine());
            sayi4 = Convert.ToInt32(Console.ReadLine());
            sayi5 = Convert.ToInt32(Console.ReadLine());

            int enbuyuk = sayi1;

            if (sayi2>enbuyuk)
            {
                enbuyuk = sayi2;
            }
            if (sayi3 > enbuyuk)
            {
                enbuyuk = sayi3;
            }
            if (sayi4 > enbuyuk)
            {
                enbuyuk = sayi4;
            }
            if (sayi5 > enbuyuk)
            {
                enbuyuk = sayi5;
            }



        }
    }
}
