using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex06_DobroNumero
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite um número: ");
            int num = int.Parse(Console.ReadLine());

            int dobro = num * 2;

            Console.WriteLine("Dobro: " + dobro);
            Console.ReadKey();
        }
    }
}
