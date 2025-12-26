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
            int deneme = 0, tahmin,rastgele, puan=100;
           
            Random rnd = new Random();
            rastgele = rnd.Next(1, 101);

            do
            {
                deneme++;
                Console.WriteLine("1-100 arası sayıyı tahmin et:");
                tahmin = Convert.ToInt32(Console.ReadLine());

                if (tahmin > rastgele && deneme<10)
                {
                    Console.WriteLine("Tahmininizi küçültün !!");
                    puan = puan - 10;
                }
                else if(tahmin < rastgele && deneme<10 )
                {
                    Console.WriteLine("Tahmininizi büyütün !!");
                    puan = puan - 10;
                }
                else if (tahmin == rastgele)
                {
                    Console.WriteLine("Tebrikler " + deneme + ". denemede bildiniz Puanınız "+ puan);
                }
                else
                {
                    Console.WriteLine("Bilemediniz 10 hakkınız bitti.");
                }
            } while (tahmin != rastgele && deneme<10);

            Console.ReadKey();
        }
    }
}
