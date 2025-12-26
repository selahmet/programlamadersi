using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yz5
{
    class Program
    {
        static void Main(string[] args)
        {
            //Faktoriyel hesabı
            int sayi,i, fakt = 1;
            Console.WriteLine("Faktoriyeli alınacak sayıyı girin:");
            sayi = Convert.ToInt32(Console.ReadLine());

            for (i = 1; i <= sayi; i++)
            {
                 fakt = fakt * i;
            }

            Console.WriteLine(fakt);

            Console.ReadKey();
        }
    }
}
