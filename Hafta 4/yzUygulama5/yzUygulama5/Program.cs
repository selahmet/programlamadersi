using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yzUygulama5
{
    class Program
    {
        static void Main(string[] args)
        {
            //İki şehir arasında belirli bir sürede aracın gitmesi gereken hızı bulan 
            //C# kodlarını yazalım. Yol = hız x zaman  --> hız=Yol/zaman

            Console.WriteLine("Yol uzunluğunu girin:");
            int yol = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Varmak istenilen süreyi girin");
            int zaman = Convert.ToInt32(Console.ReadLine());
            int hiz = yol / zaman;
            Console.WriteLine(hiz);
            
            Console.ReadKey(); 
        }
    }
}
