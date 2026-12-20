using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace _01_BankSystem
{
    internal class Hesap
    {
        private string isim;
        private string soyisim;
        private string hesapNumarasi;
        private string tcKimlikNo;
        private double bakiye = 0;
        private string pin;


        public string ahmet;

        public string Isim
        {
            get
            {
                return $"{isim.ToUpper().Substring(0, 1)}{isim.ToLower().Substring(1)}";
            }

            set
            {
                value = value.Trim();
                if (value.Length >= 3 && !value.Any(char.IsDigit))
                {
                    isim = value;
                }
                else
                {
                    Console.WriteLine("İsminizi düzgün girin!");
                    Environment.Exit(0);
                }
            }
        }
        public string Soyisim
        {
            get
            {
                return $"{soyisim.ToUpper().Substring(0, 1)}{soyisim.ToLower().Substring(1)}";
            }

            set
            {
                value = value.Trim();
                if (value.Length >= 3 && !value.Any(char.IsDigit))
                {
                    soyisim = value;
                }
                else
                {
                    Console.WriteLine("Soyisminizi düzgün girin!");
                    Environment.Exit(0);
                }
            }
        }

        public string TCKimlikNo
        {
            get
            {
                return $"*******{tcKimlikNo.Substring(7)}";
            }

            set
            {
                value = value.Trim();
                if (value.Length == 11 && value.Substring(0, 1) != "+")
                {
                    try
                    {
                        ulong.Parse(value);
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Lütfen TC Kimlik No düzgün girin!");
                        Environment.Exit(0);
                    }
                    tcKimlikNo = value;
                }
                else
                {
                    Console.WriteLine("Lütfen TC Kimlik No düzgün girin!");
                    Environment.Exit(0);
                }
            }
        }

        public string PIN
        {
            set
            {
                value = value.Trim();
                if (!(value.Length == 4))
                {
                    Console.WriteLine("Lütfen PIN düzgün girin!");
                    Environment.Exit(0);
                }
                if (!(value[0] == value[1] && value[0] == value[2] && value[0] == value[3]))
                {
                    try
                    {
                        int.Parse(value);
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Lütfen PIN düzgün girin!");
                        Environment.Exit(0);
                    }
                    pin = value;
                }
                else
                {
                    Console.WriteLine("Lütfen PIN düzgün girin!");
                    Environment.Exit(0);
                }
            }
        }

        public double Bakiye
        {
            get
            {
                return bakiye;
            }
        }

        public void ParaYatir()
        {
            Console.Write("Lütfen Yatırmak istediğiniz miktarı yazın: ");
            string miktar = Console.ReadLine();
            try
            {
                if (double.Parse(miktar) < 0)
                {
                    Console.WriteLine("Lütfen Miktarı Düzgün Giriniz!");
                    return;
                }
                else bakiye += double.Parse(miktar);
            }
            catch (Exception)
            {
                Console.WriteLine("Lütfen Miktarı Düzgün Giriniz!");
            }
        }
        public void ParaÇek()
        {
            Console.Write("Lütfen Çekmek istediğiniz miktarı yazın: ");
            string miktar = Console.ReadLine();
            try
            {
                if(double.Parse(miktar) < 0)
                {
                    Console.WriteLine("Lütfen Miktarı Düzgün Giriniz!"); 
                    return;
                }
                else if(double.Parse(miktar) > bakiye) Console.WriteLine("Yetersiz Bakiye!");
                else bakiye -= double.Parse(miktar);
            }
            catch (Exception)
            {
                Console.WriteLine("Lütfen Miktarı Düzgün Giriniz!");
            }
        }
    }
}
