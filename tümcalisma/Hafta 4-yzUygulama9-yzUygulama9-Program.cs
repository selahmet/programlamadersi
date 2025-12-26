using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yzUygulama9
{
    class Program
    {
        static void Main(string[] args)
        {
            //Sayının türünü bulan program
            Console.WriteLine("Sayıyı girin:");
            int sayi = Convert.ToInt32(Console.ReadLine());

            if (sayi>0)
            {
                Console.WriteLine("Girilen sayı pozitiftir.");
            }
            else if(sayi<0)
            {
                Console.WriteLine("Girilen sayı negatiftir.");
            }
            else
            {
                Console.WriteLine("Girilen sayı sıfırdır");
            }
            
            Console.ReadKey();
        }
    }
}
