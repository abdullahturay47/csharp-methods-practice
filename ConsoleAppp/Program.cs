namespace ConsoleAppp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("yapmak istediğiniz işlemi giriniz");
            string islem = Console.ReadLine();


            if (islem == "+")
            {
                Class1.toplam();
            }
            else if (islem == "-")
            {
                Class1.çıkarma();
            }
            else if (islem == "*")
            {
                Class1.çarpma();
            }
            else if (islem == "/")
            {
                Class1.bölme();
            }

        }






    }
}
