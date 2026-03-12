using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex05_CelsiusFahrenheit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite a temperatura em Celsius: ");
            double c = double.Parse(Console.ReadLine());

            double f = c * 9 / 5 + 32;

            Console.WriteLine("Fahrenheit: " + f);
            Console.ReadKey();
        }
    }
}
