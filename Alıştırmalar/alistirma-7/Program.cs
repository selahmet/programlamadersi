// Soru:

//Kullanıcı 0 (sıfır) girene kadar, girdiği sayıların karesini hesaplayıp ekrana yazdıran 
//bir C# programı yazınız. Program, kullanıcı 0 girdiğinde sonlanmalıdır.

Console.WriteLine("Karesini almak istediğiniz bir sayı girin:");
int sayi=Convert.ToInt32(Console.ReadLine());
do
{
    int kare = sayi * sayi;
    Console.WriteLine("Girdiğiniz sayının karesi:" + kare);
    Console.WriteLine("Karesini almak istediğiniz bir sayı girin:");
    sayi = Convert.ToInt32(Console.ReadLine());
}
while (sayi>0);
Console.WriteLine("Bye bye");
Console.ReadKey();