namespace diziApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] dizim = {13,45,32,87,12,90,456,234,90,104};

            for (int i = 0; i<dizim.Length;i++)
            {
                Console.WriteLine(dizim[i]);
            }

            foreach (int j in dizim)
            {
                Console.WriteLine(j);
            }

            Console.ReadKey();



        }
    }
}
