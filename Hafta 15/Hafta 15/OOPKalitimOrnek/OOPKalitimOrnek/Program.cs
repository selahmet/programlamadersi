namespace OOPKalitimOrnek
{
    internal class Program
    {
        //Temel (base) sınıf
        public class Musteri
        {
            public string Ad;
            public string Soyad;
            public string Sehir;

            public void YazAdSoyad()
            {
                Console.WriteLine(Ad +" "+ Soyad);
            }
        }
        public class YerelMusteri : Musteri
        {
            public int aylikOdeme;

            public void YazAylikOdeme()
            {
                Console.WriteLine("Aylık ödeme:"+ aylikOdeme);
            }
        }
        public class YabanciMusteri:Musteri
        {
            public int yillikOdeme;
            public string Ulke;
            public void YazYillikOdeme()
            {
                Console.WriteLine("Yıllık ödeme "+yillikOdeme);
            }
        }

        static void Main(string[] args)
        { //YerelMusteri sınıfından bir nesne türettik
            YerelMusteri ym = new YerelMusteri();
            ym.Ad = "Ahmet";
            ym.Soyad = "Demir";
            ym.Sehir = "Kütahya";
            ym.aylikOdeme = 2000;
            ym.YazAdSoyad();
            ym.YazAylikOdeme();

            Console.WriteLine("------");
            YabanciMusteri ybm = new YabanciMusteri();
            ybm.Ad = "John";
            ybm.Soyad = "Smith";
            ybm.Sehir = "Washington";
            ybm.yillikOdeme = 30000;
            ybm.Ulke = "ABD";
            ybm.YazAdSoyad();
            ybm.YazYillikOdeme();
        }
    }
}
