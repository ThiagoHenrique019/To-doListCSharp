using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace To_Do_LIST
{
    internal class Program
    {
        static int proxid = 1;

        static void Main(string[] args)
        {
            List<Tarefa> tarefas = new List<Tarefa>();
            string opcao;
             bool primeiravez = true;

            do
            {

                // nome lista de tarefas variavel
                if (primeiravez == true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\n--- Lista de Tarefas ---");
                    primeiravez = false;
                    Console.ResetColor();
                }

                else if(primeiravez == false)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\n--- Lista de Tarefas atualizada---");
                    Console.ResetColor();
                }
                tarefas.ForEach(t =>
                {
                    Console.Write("Aqui está seu ID: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"{t.id} - ");
                    Console.ResetColor();

                    Console.Write("A sua descrição: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"{t.descricao} - ");
                    Console.ResetColor();

                    Console.Write("A sua data e hora da criação: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{t.dataCriacao} - {(t.concluida ? "Concluída" : "Pendente")}");
                    Console.ResetColor();
                });

                // Menu das perguntas
                Console.WriteLine("\nEscolha uma opção:");
                Console.WriteLine("1 - Adicionar tarefa");

                Console.WriteLine("2 - Concluir tarefa");
                Console.WriteLine("3 - Histórico");
                Console.WriteLine("0 - Sair");
                opcao = Console.ReadLine();

                if (opcao == "1")
                {
                    Console.WriteLine("Digite a descrição da tarefa:");
                    tarefas.Add(new Tarefa
                    {

                        id = proxid++,
                        descricao = PrimeiraLetraMaiuscula(Console.ReadLine()),
                        dataCriacao = DateTime.Now,
                        concluida = false
                    });
                    Console.WriteLine("Tarefa adicionada!");
                }
                else if (opcao == "2")
                {
                    Console.WriteLine("Qual é o ID da tarefa concluída?");
                    if (int.TryParse(Console.ReadLine(), out int idConcluida))
                    {
                        var tarefa = tarefas.Find(t => t.id == idConcluida);
                        if (tarefa != null)
                        {
                            tarefa.concluida = true;
                            tarefa.dataconcluida = DateTime.Now;
                            Console.WriteLine("Tarefa marcada como concluída!");
                        }
                        else
                        {
                            Console.WriteLine("Tarefa não encontrada.");
                        }
                    }
                }
                else if (opcao == "3")
                {
                    if (tarefas.Count < 3)
                    {
                        Console.WriteLine("Histórico disponível somente com 3 ou mais tarefas.");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("\n--- Histórico de tarefas ---");
                        Console.ResetColor();

                        foreach (var t in tarefas)
                        {
                            Console.Write($"ID: {t.id} - ");
                            Console.Write($"Descrição: {t.descricao} - ");
                            Console.Write($"Status: {(t.concluida ? "Concluída" : "Pendente")} - ");
                            Console.WriteLine($"Criada em: {t.dataCriacao}" +
                                              (t.concluida ? $" - Concluída em: {t.dataconcluida}" : ""));
                        }
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\nVoltando ");
                        Console.ResetColor();
                    }
                }

                else
                {
                    Console.WriteLine("Entrada inválida! Digite um número valido.");
                }
                

            } while (opcao != "0");

            Console.WriteLine("Programa encerrado.");
        }
        //classe tarefa com suas variaveis
        class Tarefa
        {
            public int id;
            public string descricao;
            public DateTime dataCriacao;
            public DateTime? dataconcluida;
            public bool concluida;
            public  string idfala = "ID da tarefa:";
        }
        //metodo de letra maiuscula
        static string PrimeiraLetraMaiuscula(string texto)
        { if (texto == null) return texto;
        return texto.Substring(0,1).ToUpper() + texto.Substring(1);
                }
    }
}
