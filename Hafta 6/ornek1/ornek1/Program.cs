namespace ornek1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Kullanıcının girdiği dakikanın, kaç saat va kaç dakika
            //olduğunu bulalım

            Console.WriteLine("Dakikayı girin:");
            int dakika = Convert.ToInt32(Console.ReadLine());

            int saat = dakika / 60;
            int kalandakika = dakika % 60;
            Console.WriteLine(saat + " " + kalandakika);

            Console.WriteLine(dakika+" dakika : "+saat+" saat "+kalandakika+" dakika");

            Console.ReadKey();


        }
    }
}
