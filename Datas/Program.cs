using System;

class Program
{
    static void Main()
    {
        int opcaoFormato;

        while (true)
        {
            Console.WriteLine("Escolha o formato da data:");
            Console.WriteLine("1 - Padrão do sistema");
            Console.WriteLine("2 - Simples");
            Console.WriteLine("3 - Longo");
            Console.WriteLine("4 - Longo personalizado");
            Console.WriteLine("5 - RFC1123");

            if (int.TryParse(Console.ReadLine(), out opcaoFormato) && opcaoFormato >= 1 && opcaoFormato <= 5)
                break;

            Console.WriteLine("Opção inválida! Tente novamente.\n");
        }

        Console.WriteLine("\nEscolha o evento:");
        Console.WriteLine("1 - ENIAC");
        Console.WriteLine("2 - RFC1");
        Console.WriteLine("3 - Alan Turing");

        int opcaoEvento = int.Parse(Console.ReadLine());

        DateTime data;
        string nome = "";
        string descricao = "";

        switch (opcaoEvento)
        {
            case 1:
                data = new DateTime(1946, 8, 15);
                nome = "ENIAC";
                descricao = "Primeiro computador eletrônico do mundo.";
                break;

            case 2:
                data = new DateTime(1969, 4, 17);
                nome = "RFC1";
                descricao = "Publicação da RFC1, marco da internet.";
                break;

            case 3:
                data = new DateTime(1912, 6, 23);
                nome = "Alan Turing";
                descricao = "Nascimento do pai da computação.";
                break;

            default:
                Console.WriteLine("Evento inválido.");
                return;
        }

        DataConfiguracao config = new DataConfiguracao(data);
        config.ConfigurarFormato(opcaoFormato);

        config.ExibirCabecalho(nome);
        Console.WriteLine(descricao);
    }
}