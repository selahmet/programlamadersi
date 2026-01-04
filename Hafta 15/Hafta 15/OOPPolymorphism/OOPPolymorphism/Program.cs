namespace OOPPolymorphism
{
    //burada 2 anahtar sözcüğe ihtiyç var. virtual ve override, Temel sınıfımızın virtual(sanal)
    //olması gerekiyor.
    //override metod sanal metodu geçersiz bırakır
    public class TemelSinif
    {
        virtual public void Yazdir()
        {
            Console.WriteLine("Temel sınıf metodu çağrıldı.");
        }
    }
    public class TureyenSinif1 : TemelSinif
    {
        override public void Yazdir()
        {
            Console.WriteLine("Türeyen sınıf 1 metodu çağrıldı.");
        }
    }
    public class TureyenSinif2 : TemelSinif
    {
        override public void Yazdir()
        {
            Console.WriteLine("Türeyen sınıf 2 metodu çağrıldı");
        }
    }
    public class TureyenSinif3 : TemelSinif
    {
        //metof isimleri aynı, gövdeler farklı.
        //Burada gövde başka işlemde yapıyor olabilir, önemli olan metod isminin aynı olması
        override public void Yazdir()
        {
            Console.WriteLine("Türeyen sınıf 3 metodu çağrıldı.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Türeyen sınıfa ilişkin bir referans temel sınıfa ilişkin bir referansa atanabilir.
            //Bu da çok biçimliliğin bir alt yapısını oluşturur.
            TemelSinif ts1 = new TureyenSinif1();
            ts1.Yazdir();

            TemelSinif ts2 = new TureyenSinif2();
            ts2.Yazdir();

            TemelSinif ts3 = new TureyenSinif3();
            ts3.Yazdir();
        }
    }
}
