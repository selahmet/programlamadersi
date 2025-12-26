using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yz8
{
    class Program
    {
        static void Main(string[] args)
        {
            //Sayı Tahmin
            int tahmin, rastgele, deneme=0;
            Random rnd = new Random();
            rastgele = rnd.Next(1, 11);

            do
            {
                deneme++;
                Console.WriteLine("1-1000 arası sayıyı tahmin et:");
                tahmin = Convert.ToInt32(Console.ReadLine());

                if (tahmin == rastgele)
                {
                    Console.WriteLine("Tebrikler "+deneme+". denemede bildiniz");
                }
                else
                {
                    Console.WriteLine("Bilemediniz:((");
                }
            } while (tahmin != rastgele);

            Console.ReadKey();
        }
    }
}
