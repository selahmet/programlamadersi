using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yzUygulama4
{
    class Program
    {
        static void Main(string[] args)
        {
            //Karenin çevresini hesaplayan programı yazalım
            Console.WriteLine("Karenin kenarını girin:");
            int kenar = Convert.ToInt32(Console.ReadLine());
            int cevre =kenar * 4;
            Console.WriteLine("Karenin çevresi="+cevre);

            Console.ReadKey();

        }
    }
}
