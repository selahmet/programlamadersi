using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yz7
{
    class Program
    {
        static void Main(string[] args)
        {
            //Rastgele sayı üretme
            Random rnd = new Random();
            int sayi=rnd.Next(10,100);  // 10-100 arası sayı üretir; 10 dahil, 100 dahil değil   
            Console.WriteLine(sayi);
            Console.WriteLine("--------------");

            // [40,123]
            Random rnd1 = new Random();
            int a = rnd1.Next(40,124);  // 10-100 arası sayı üretir; 10 dahil, 100 dahil değil   
            Console.WriteLine(a);
            Console.WriteLine("--------------");

            //[100-1000) arası rastgele 100 sayı üretip ekrana yazalım
            Random rastgele = new Random();

            for (int i = 1; i <= 100; i++)
            {
                int sayim = rastgele.Next(100, 1000);
                Console.WriteLine(sayim);
            }
            


            Console.ReadKey();
        }
    }
}
