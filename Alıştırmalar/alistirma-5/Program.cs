using System;

// Soru:

//Kullanıcıdan bir tam sayı alan ve bu sayıyı TekMiCiftMi
//adında yazacağınız yeni bir metoda gönderen bir program yazınız.
//Bu yeni metot, aldığı sayının tek mi yoksa çift mi olduğunu 
// kontrol edip sonucu ekrana yazdırmalıdır.
class Program
{
    static void Main(string[] args)
    {
        // 1. Kullanıcıdan sayıyı burada alın
        Console.WriteLine("Bir sayı giriniz:");
        int gelenSayi= Convert.ToInt32(Console.ReadLine());
        // 4. Metodu burada çağırın
        TekMiCiftMi(gelenSayi);
    }

    // 2. Yeni metodu buraya yazın

    public static void TekMiCiftMi(int gelenSayi)
    {
        // 3. if-else bloğunu buraya yazın
        if (gelenSayi % 2 == 0)
        {
            Console.WriteLine("Bu sayı çifttir.");

        }
        else
        {
            Console.WriteLine("Bu sayı tektir.");
        }

    }
}
