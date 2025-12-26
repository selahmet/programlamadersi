namespace ornek7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Kullanıcının girdiği 2 sayı arasındaki sayıları toplayan
            //c# kodlarını yazınız
            int toplam = 0;

            Console.WriteLine("1. sayıyı girin:");
            int sayi1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("2. sayıyı girin:");
            int sayi2 = Convert.ToInt32(Console.ReadLine());

            for (int i = sayi1; i <= sayi2; i++)
            {
                toplam = toplam + i;
            }
            Console.WriteLine(toplam);
            Console.ReadKey();
        }
    }
}
