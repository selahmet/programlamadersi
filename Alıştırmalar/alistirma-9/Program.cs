//Soru:

//Kullanıcıdan bir tam sayı alan, bu sayının faktöriyelini hesaplayan ve en son bulduğu
//sonucun tek mi yoksa çift mi olduğunu ekrana yazdıran bir C# programı yazınız.

//Hatırlatma: 5 faktöriyel(5!) = 5 * 4 * 3 * 2 * 1 = 120

Console.WriteLine("Faktöriyel alınacak bir sayı giriniz:");
int sayi=Convert.ToInt32(Console.ReadLine());
int faktoriyel = 1;

for (int i = sayi; i >= 1; i--)
{
    faktoriyel = faktoriyel * i;
}
Console.WriteLine("Faktöriyel:"+faktoriyel);
if (faktoriyel % 2 == 0)
{
    Console.WriteLine($"{sayi} Faktöriyeli çifttir.");

}
else
{
    Console.WriteLine($"{sayi} Faktöriyeli tektir.");
}
    Console.ReadKey();