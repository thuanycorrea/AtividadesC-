using System;
using System.Collections.Generic;
using System.Linq;

namespace SomaSoma
{
    class Program
    {
        static void Main(string[] args)
        {
            int quantidade = 0;

            Console.Write("Quantos números deseja informar? (3 a 10): ");
            while (!int.TryParse(Console.ReadLine(), out quantidade) || quantidade < 3 || quantidade > 10)
            {
                Console.Write("Valor inválido. Digite entre 3 e 10: ");
            }

            List<double> numeros = new List<double>();

            for (int i = 0; i < quantidade; i++)
            {
                double num;
                Console.Write($"Digite o número {i + 1}: ");

                while (!double.TryParse(Console.ReadLine(), out num))
                {
                    Console.Write("Valor inválido. Digite um número válido: ");
                }

                numeros.Add(num);
            }

            // Calcular usando métodos tradicionais
            double somaTrad = CalcularSoma(numeros);
            double mediaTrad = CalcularMedia(numeros);

            Console.WriteLine($"\nSoma (tradicional): {somaTrad}");
            Console.WriteLine($"Média (tradicional): {mediaTrad}");

            // Calcular usando LINQ
            double somaLinq = numeros.Sum();
            double mediaLinq = numeros.Average();

            Console.WriteLine($"\nSoma (LINQ): {somaLinq}");
            Console.WriteLine($"Média (LINQ): {mediaLinq}");
        }

        // Método para soma
        static double CalcularSoma(List<double> lista)
        {
            double soma = 0;
            foreach (double num in lista)
            {
                soma += num;
            }
            return soma;
        }

        // Método para média
        static double CalcularMedia(List<double> lista)
        {
            double soma = CalcularSoma(lista);
            return soma / lista.Count;
        }
    }
}