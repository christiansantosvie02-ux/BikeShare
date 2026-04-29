using System;
using System.Collections.Generic;

namespace BikeShareSP
{
    class Program
    {    
        static List<string> bicicletas = new List<string> { "Caloi City - ID 001", "Monark Urban - ID 002" };

        static void Main(string[] args)
        {
            Console.WriteLine("=== BikeShare SP - Sistema de Gestão (Versão Alpha) ===");

            bool emExecucao = true;
            while (emExecucao)
            {
                Console.WriteLine("\nSelecione uma opção:");
                Console.WriteLine("1 - Listar Bicicletas Disponíveis [REQ-01]");
                Console.WriteLine("2 - Cadastrar Nova Bicicleta [REQ-02]");
                Console.WriteLine("3 - Realizar Aluguel [REQ-03]");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        ListarBikes(); 
                        break;

                    case "2":
                        CadastrarBike(); 
                        break;

                    case "3":
                        AlugarBike();
                        break;

                    case "0":
                        emExecucao = false;
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

        static void ListarBikes()
        {
            Console.WriteLine("\n--- Bicicletas no Sistema ---");
            foreach (var bike in bicicletas)
            {
                Console.WriteLine($"- {bike}");
            }
        }

        static void CadastrarBike()
        {
            Console.Write("Digite o nome da nova bicicleta: ");
            string nome = Console.ReadLine();

            if (nome == "")
            {
                Console.WriteLine("Erro: não é permitido cadastrar nomes vazios.");
            }
            else
            {
                bicicletas.Add(nome);
                Console.WriteLine("Bicicleta cadastrada com sucesso!");
            }
        }

        static void AlugarBike()
        {
            Console.Write("Digite o nome da bicicleta para alugar: ");
            string nome = Console.ReadLine();

            bool encontrada = false;

            for (int i = 0; i < bicicletas.Count; i++)
            {
                if (bicicletas[i] == nome)
                {
                    bicicletas.RemoveAt(i);
                    Console.WriteLine("Bicicleta removida da lista (alugada).");
                    encontrada = true;
                    break;
                }
            }

            if (!encontrada)
            {
                Console.WriteLine("Erro: bicicleta não encontrada.");
            }
        }
    }
}