namespace diziApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Kullanıcıdan 5 sayı alıp diziye atayıp
            //ve ekrana basan programın kodlarını yazalım

            int[] sayilar = new int[5];

            for (int i = 0; i < sayilar.Length; i++)
            {
                Console.WriteLine((i+1)+".sayıyı girin");
                sayilar[i] = Convert.ToInt32(Console.ReadLine());
            }

            for (int j= 0;j<sayilar.Length;j++)
            {
                Console.WriteLine(sayilar[j]);
            }

        }
    }
}
