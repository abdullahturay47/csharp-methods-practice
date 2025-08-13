using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppp
{
    internal class Class1
    {
       internal static void toplam()
       {
            Console.WriteLine("bir sayı giriniz");
            int sayı1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("bir sayı giriniz");
            int sayı2 = Convert.ToInt32(Console.ReadLine());

            int toplam = sayı1 + sayı2;

            Console.WriteLine("toplam" + toplam);
       }

        internal static void çıkarma()
        {
            Console.WriteLine("bir sayı giriniz");
            int sayı1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("bir sayı giriniz");
            int sayı2 = Convert.ToInt32(Console.ReadLine());

            int toplam = sayı1 - sayı2;

            Console.WriteLine("toplam" + toplam);
        }

        internal static void çarpma()
        {
            Console.WriteLine("bir sayı giriniz");
            int sayı1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("bir sayı giriniz");
            int sayı2 = Convert.ToInt32(Console.ReadLine());

            int toplam = sayı1 * sayı2;

            Console.WriteLine("toplam" + toplam);
        }
        internal static void bölme()
        {
            Console.WriteLine("bir sayı giriniz");
            int sayı1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("bir sayı giriniz");
            int sayı2 = Convert.ToInt32(Console.ReadLine());

            int toplam = sayı1 / sayı2;

            Console.WriteLine("toplam" + toplam);
        }

    }
}
