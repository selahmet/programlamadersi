namespace ornek2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //girilen sayının çift mi, tek mi olduğunu bulan program
            Console.WriteLine("Bir sayı girin:");
            int sayi = Convert.ToInt32(Console.ReadLine());

            if (sayi % 2 == 0)
            {
                Console.WriteLine("Girilen sayı çifttir");
            }
            else
            {
                Console.WriteLine("Girilen sayı tektir");
            }
            Console.ReadKey();

        }
    }
}
