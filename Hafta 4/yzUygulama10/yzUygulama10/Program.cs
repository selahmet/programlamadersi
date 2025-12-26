using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yzUygulama10
{
    class Program
    {
        static void Main(string[] args)
        {
            //Not ortalamasına göre harf atamasım yapan program
            Console.WriteLine("Vize notunuzu girin:");
            int vize = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Final notunuzu girin:");
            int final = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ödev notunuzu girin:");
            int odev = Convert.ToInt32(Console.ReadLine());

            int ortalama = vize * 30 / 100 + final * 50 / 100 + odev * 20 / 100;
            Console.WriteLine("Ortalama:" + ortalama);

            if ((vize>=0 && vize<=100) && (final>=0 && final<=100) && (odev>=0 && odev<=100))
            {
                if (ortalama >= 90 && ortalama <= 100)
                {
                    Console.WriteLine("AA");
                }
                else if (ortalama >= 70 && ortalama < 90)
                {
                    Console.WriteLine("BB");
                }
                else if (ortalama >= 50 && ortalama < 70)
                {
                    Console.WriteLine("CC");
                }
                else if (ortalama >= 40 && ortalama < 50)
                {
                    Console.WriteLine("DD");
                }
                else
                {
                    Console.WriteLine("FF");
                }
            }
            else
            {
                Console.WriteLine("Lütfen vize,final ve ödev notlarını 0-100 aralığında giriniz!!");
            }


            Console.ReadKey();
        }
    }
}
