using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex07_DolarReal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o valor em dólar: ");
            double dolar = double.Parse(Console.ReadLine());

            double taxa = 5.0;

            double reais = dolar * taxa;

            Console.WriteLine("Valor em reais: R$ " + reais);
            Console.ReadKey();
        }
    }
}
