using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yz4
{
    class Program
    {
        static void Main(string[] args)
        {
            //Ahmet Demir ismini ekrana 10 defa yazan program
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Ahmet Demir");
            }
            Console.WriteLine("_____________________");

            //1-100 arası sayıları birer artan şekilde alt alta ekrana yazalım
            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("_____________________");

            //Ahmet Demir ismini ekrana 10 defa yazan program
            int sayac = 1;
            while (sayac<=10)
            {
                Console.WriteLine("Ahmet Demir");
                sayac++;                            //sayac = sayac + 1;
            }
            Console.WriteLine("_____________________");

            //1-100 arası sayıları birer artan şekilde alt alta ekrana yazalım

            int a = 1;
            while (a<=100)
            {
                Console.WriteLine(a);
                a++;
            }
            Console.WriteLine("_____________________");

            int b = 1;
            do
            {
                Console.WriteLine("Ahmet Demir");
                b++;
            } while (b<=10);

            Console.WriteLine("_____________________");

            int c = 1;
            do
            {
                Console.WriteLine(c);
                c++;
            } while (c<=100);





            Console.ReadKey();


        }
    }
}
