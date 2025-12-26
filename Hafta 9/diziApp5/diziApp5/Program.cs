namespace diziApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] Sayilar = { 10, 56, 34, 45, 3, 15 };

            double toplam = Sayilar.Sum();  //dizideki elemanları toplar
            Console.WriteLine("Toplam="+toplam);
            double ortalama = Sayilar.Average();//dizideki elemanların ortalamasını alır
            Console.WriteLine("Ortalama=" + ortalama); 

            Array.Sort(Sayilar);    //Diziyi küçükten büyüğe sıralar
            Array.Reverse(Sayilar); //Dizi ters çevirir.

            foreach (int i in Sayilar)
            {
                Console.WriteLine(i);
            }
        }
    }
}
