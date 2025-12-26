using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yzUygulama3
{
    class Program
    {
        static void Main(string[] args)
        {
            //Kullanıcının girdiği 3 sayıyı toplayan ve sonucunu ekrana yazan
            //C# kodlarını yazınız.
            Console.WriteLine("1. sayıyı girin:");
            int sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("2. sayıyı girin:");
            int sayi2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("3. sayıyı girin:");
            int sayi3 = Convert.ToInt32(Console.ReadLine());

            int toplam = sayi1 + sayi2 + sayi3;
            Console.WriteLine("Toplam="+toplam);

            Console.ReadKey();
        }
    }
}
