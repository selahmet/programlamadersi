namespace DiziApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Dizi(Array):Aynı türdeki verilerin bir isim altında 
             * saklamaya yarayan veri yapısıdır. İndeks 0 ile başlar
             * Dizi tanımlama             
             */
            //Diziye sonradan atama
            //indeksler 0 ile başlar
            int[] dizi = new int[3];
            dizi[0] = 10;
            dizi[1] = 20;
            dizi[2] = 30;

            int[] dizi1 = { 12, 34, 65, 98, 198 };
            Console.WriteLine(dizi1[2]);
            Console.WriteLine(dizi1[4]);
            Console.WriteLine(dizi1.Length); //dizi uzunluğu

            string[] sehirler = {"Ankara", "İstanbul", "İzmir" };
            Console.WriteLine(sehirler[1]);
            Console.WriteLine(sehirler[0]);






        }
    }
}
