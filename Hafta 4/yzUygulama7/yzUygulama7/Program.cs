using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yzUygulama7
{
    class Program
    {
        static void Main(string[] args)
        {
        Console.WriteLine("Vize notunu girin:");
        int vize = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Ödev notunu girin:");
        int odev = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Final notunu girin:");
        int final = Convert.ToInt32(Console.ReadLine());

        int ortalama = (vize * 30 / 100) + (odev * 20 / 100) + (final * 50 / 100);
        Console.WriteLine(ortalama);

       Console.ReadKey();
                

        }
    }
}
