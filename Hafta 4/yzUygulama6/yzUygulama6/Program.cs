using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yzUygulama6
{
    class Program
    {
        static void Main(string[] args)
        {
            //Çalışanın zamlı maaşını hesaplayan programı yazalım

            Console.WriteLine("Mevcut maaşınızı girin:");
            int maas = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Aldığınız zam oranını girin:");
            int zamorani = Convert.ToInt32(Console.ReadLine());

            int yeniMaas = maas + maas * zamorani / 100;
            Console.WriteLine("Yeni maaşınız:"+yeniMaas);
             
            Console.ReadKey();



        }
    }
}
