using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string secim;



            Hesap hesap = new Hesap();

            Console.Write("Lütfen hesap açmak için isim soyisim giriniz: ");
            string[] ahmet = Console.ReadLine().Split(' ');
            hesap.Soyisim = ahmet[ahmet.Length - 1];
            Array.Resize(ref ahmet, ahmet.Length - 1);
            hesap.Isim = String.Join(" ", ahmet);

            Console.Write("Lütfen hesap açmak için TC giriniz: ");
            hesap.TCKimlikNo = Console.ReadLine();

            Console.Write("Lütfen hesap açmak için PIN giriniz: ");
            hesap.PIN = Console.ReadLine();

            while (true)
            {
                Menu();
                Console.WriteLine("");
                Console.Write("Yapmak İstediğiniz İşlemi Seçin: ");
                secim = Console.ReadLine();

                switch (secim)
                {
                    case "1": hesap.ParaYatir(); break;
                    case "2": hesap.ParaÇek(); break;
                    case "3": BilgileriGöster(); break;
                    case "4": return; break;
                    default: Console.WriteLine("Lütfen Geçerli Giriş Yapınız!") ; break;
                }
                void HesapAç()
                {
                    hesap = new Hesap();
                    Console.Write("Lütfen Hesap PIN oluşturun 4 Haneli sayı: ");
                    hesap.PIN = Console.ReadLine();
                }


                 void BilgileriGöster()
                {
                    Console.WriteLine("İsim Soyisim: " + hesap.Isim + " " + hesap.Soyisim);
                    Console.WriteLine("TC Kimlik NO: " + hesap.TCKimlikNo);
                    Console.WriteLine("Bakiye: " + hesap.Bakiye);
                }

    }
        }

        static void Menu()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(" Ahmet Bank ");
            Console.ResetColor();
            Console.WriteLine("");
            Console.WriteLine("1- Para Yatır");
            Console.WriteLine("2- Para Çek");
            Console.WriteLine("3- Hesap Bilgilerini Göster");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("4- Çıkış");
            Console.ResetColor();
            Console.WriteLine("");
            Console.WriteLine("------------------------------------------");
        }


    }
}
