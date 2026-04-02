using System;

namespace JogarDados
{
    class Program
    {
        static void Main(string[] args)
        {
            string jogador1, jogador2;

            Console.WriteLine("Digite o nome do primeiro jogador: ");
            jogador1 = Console.ReadLine();
            Console.WriteLine("Digite o nome do segundo jogador: ");
            jogador2 = Console.ReadLine();
             
           while( jogador2 == jogador1)
           {
            Console.WriteLine("Os nomes não podem ser iguais! Digite um nome diferente: ");
            jogador2 = Console.ReadLine();
           }
            
            int pontoJogador1 = 0;
            int pontoJogador2 = 0;

            if(int rodada = 1, rodada <= 3; rodada++)
        }
    }
}