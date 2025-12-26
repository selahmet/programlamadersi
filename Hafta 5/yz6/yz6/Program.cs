using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yz6
{
    class Program
    {
        static void Main(string[] args)
        {
            //0-100 arası sayıları 2'şer artan şekilde ekrana yazın
            for (int i = 0; i <= 100; i=i+2)
            {
                Console.WriteLine(i); 
            }

            //34-124 arası sayıları 7'şer artan şekilde ekrana yazın
            for (int i = 34; i <= 124; i = i + 7)
            {
                Console.WriteLine(i);
            } 

            Console.ReadKey();
        }
    }
}
