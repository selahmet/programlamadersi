using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yzUygulama8
{
    class Program
    {
        static void Main(string[] args)
        {
            //Girilen 2 sayıdan büyüğünü bulan programı yazalım
            Console.WriteLine("1. sayıyı girin:");
            int sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("2. sayıyı girin:");
            int sayi2 = Convert.ToInt32(Console.ReadLine());

            if (sayi1>sayi2)
            {
                Console.WriteLine("1.sayı büyüktür");
            }
            else
            { 
                Console.WriteLine("2. sayı büyüktür");
            }
            Console.ReadKey();
        }
    }
}
