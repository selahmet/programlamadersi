namespace diziApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //5 elemanlı bir dizi için kullanıcıdan gelecek sayıları toplayalım

            int[] Number1 = new int[5];
            int toplam = 0;
            int ortalama;

            for (int i = 0; i < Number1.Length; i++)
            {
                Console.WriteLine((i+1)+". sayıyı girin:");
                Number1[i]= Convert.ToInt32(Console.ReadLine());

                toplam = toplam + Number1[i];   
            }

            Console.WriteLine(toplam);
            ortalama = toplam / Number1.Length;
            Console.WriteLine(ortalama);

            Console.ReadKey();
        }
    }
}
