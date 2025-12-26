namespace OOPApp4
{
    public class SayiBulucu
    {
        public int BuyukOlaniBul(int sayi1, int sayi2)
        {
            int sonuc;
            if (sayi1 < sayi2)
                sonuc = sayi2;
            else
                sonuc = sayi1;
            return sonuc;
        }   
    }
    public class Program
    {
        static void Main(string[] args)
        {
            SayiBulucu sb = new SayiBulucu();
            int a = 100;
            int b = 25;
            int snc = sb.BuyukOlaniBul(a, b);
            Console.WriteLine("Büyük olan sayı: " + snc);
        }
    }
}
