using System;

namespace ConvertUsdRub
{
    class Program
    {
        static void Main(string[] args)
        {
            double usdToRub = 80.22;
            double usdToSom = 81.20;
            double USD;

            Console.WriteLine("Введите сумму в USD: ");
            USD = double.Parse(Console.ReadLine());

            Console.WriteLine(USD + " USD в RUB = " + USD * usdToRub);
            Console.WriteLine(USD + " USD в Som = " + USD * usdToSom);

        }
    }
}