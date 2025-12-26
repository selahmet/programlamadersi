//Sınav Hazırlık Sorusu 2: do -while ve switch-case (Kullanıcı Kontrollü Döngü)
//Kullanıcıya "1- Toplama", "2- Çarpma", "0- Çıkış" seçeneklerini sunan basit bir hesap makinesi yapın.

//Program, kullanıcı '0' girene kadar do -while döngüsü ile çalışmaya devam etmelidir.

//Kullanıcı 1 veya 2'yi seçerse, iki sayı isteyip ilgili işlemi yapmalı ve sonucu göstermelidir.

//Program, işlem seçimi için switch-case yapısını kullanmalıdır.

//Kullanıcı 0 girerse program sonlanmalıdır.




int islem;
do
{
    Console.WriteLine("Toplama işlemi için 1, Çarpma işlemi için 2, Çıkmak için 0 seçiniz..");
    islem = Convert.ToInt32(Console.ReadLine());
    switch (islem)
        {
	        case 1:
		        Console.WriteLine("sayi1 giriniz:");
		        int sayi1=Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("sayi2 giriniz:");
                int sayi2 = Convert.ToInt32(Console.ReadLine());
		        Console.WriteLine("Toplama işlemi sonucu: " + (sayi1 + sayi2));
		        break;
            case 2:
                Console.WriteLine("sayi1 giriniz:");
                int sayi3 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("sayi2 giriniz:");
                int sayi4 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Toplama işlemi sonucu: " + (sayi3 * sayi4));
                break;
            default:
            Console.WriteLine("Lütfen geçerli bir sayı giriniz...");
            break;
        }
} while (islem!=0);
Console.WriteLine("Elveda be gülüm..");

Console.ReadKey();
