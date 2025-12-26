namespace NYPApp1
{

    public class Ucgen
    {
        public int a;  //public: diğer sınıflardan erişilebilir, private: erişilemez
        public int b;
        public int c;

        //Kapsülleme
        public int A                //property
        {
            get { return a; }
            set
            {
                if (value <= 0) Console.WriteLine("Hatalı bilgi !!");
                else a = value;
            }
        }
        public int B
        {
            get { return b; }
            set
            {
                if (value <= 0) Console.WriteLine("Hatalı bilgi !!!");
                else b = value;
            }
        }
        public int C
        {
            get { return c; }
            set
            {
                if (value <= 0) Console.WriteLine("Hatalı bilgi !!!");
                else c = value;
            }
        }
    }
    
    public class Program
    {
        static void Main(string[] args)
        {
            Ucgen ucgen = new Ucgen(); //Ucgen adlı sınıftan bir nesne türettik
            ucgen.A = 3;
            ucgen.B = -4;
            ucgen.C = 5;

            Console.WriteLine("Üçgenin a kenar uzunluğu " + ucgen.A);
            Console.WriteLine("Üçgenin b kenar uzunluğu " + ucgen.B);
            Console.WriteLine("Üçgenin c kenar uzunluğu " + ucgen.C);



        }
    }
}
