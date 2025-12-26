namespace quizProgramlama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Lokman DOĞAN
            //100-300 arası random 2 sayı üretip bu sayılar arasındaki
            //sayıları alt alta ekrana yazan kodları oluşturun.

        
            Random rnd = new Random();
            int sayi1=rnd.Next(100,301);
            int sayi2 = rnd.Next(100, 301);

            Console.WriteLine("Sayı 1=" + sayi1);
            Console.WriteLine("Sayı 2=" + sayi2);

            if (sayi1<sayi2)
            {
                for (int i = sayi1; i <= sayi2; i++)
                {
                    Console.WriteLine(i);
                }
            }
            else
            {
                for (int i = sayi2; i <= sayi1; i++)
                {
                    Console.WriteLine(i);
                }
            }



                Console.ReadKey();




        }
    }
}
