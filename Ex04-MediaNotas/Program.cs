using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex04_MediaNotas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite a primeira nota: ");
            double n1 = double.Parse(Console.ReadLine());

            Console.Write("Digite a segunda nota: ");
            double n2 = double.Parse(Console.ReadLine());

            Console.Write("Digite a terceira nota: ");
            double n3 = double.Parse(Console.ReadLine());

            double media = (n1 + n2 + n3) / 3;

            Console.WriteLine("Média: " + media);

            if (media >= 7)
            {
                Console.WriteLine("Aluno aprovado");
            }
            else
            {
                Console.WriteLine("Aluno reprovado");
            }

            Console.ReadKey();
        }
    }
}
