using System;
using System.Collections.Generic;
using System.Text;
using SistemaTarefas.Controllers;
using SistemaTarefas.Models;
using SistemaTarefas.Repositories;


var repoUsuarios = new RepositorioUsuarios();
var repoTarefas = new RepositorioTarefas();
var tarefaController = new TarefaController(repoTarefas); 

while (true)
{
    Console.WriteLine("\n=== Sistema de Tarefas ===");
    Console.WriteLine("1 - Criar usuário");
    Console.WriteLine("2 - Criar tarefa");
    Console.WriteLine("3 - Listar tarefas");
    Console.WriteLine("4 - Alterar status");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");

    var opc = Console.ReadLine();

    if (opc == "0") break;

    switch (opc)
    {
        case "1":
            Console.Write("Nome do usuário: ");
            var nome = Console.ReadLine()!; 
            repoUsuarios.Criar(nome);
            Console.WriteLine("Usuário criado!");
            break;

        case "2":
            Console.Write("Título: ");
            var titulo = Console.ReadLine()!;
            Console.Write("Descrição: ");
            var desc = Console.ReadLine()!;
            Console.Write("ID do responsável (ou 0): ");

            
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Usuario? resp = id == 0 ? null : repoUsuarios.BuscarPorId(id);
                tarefaController.Criar(titulo, desc, resp);
                Console.WriteLine("Tarefa criada!");
            }
            else
            {
                Console.WriteLine("ID inválido!");
            }
            break;

        case "3":
            var tarefas = tarefaController.Listar();
            
            tarefas.ForEach(t => Console.WriteLine(t));
            break;

        case "4":
            Console.Write("ID da tarefa: ");
            if (int.TryParse(Console.ReadLine(), out int tid))
            {
                Console.WriteLine("Novo status: 0=Pendente, 1=EmAndamento, 2=Concluída");
                if (int.TryParse(Console.ReadLine(), out int statusInt))
                {
                    var ns = (StatusTarefa)statusInt;
                    if (tarefaController.AlterarStatus(tid, ns))
                        Console.WriteLine("Status alterado!");
                    else
                        Console.WriteLine("Tarefa não encontrada.");
                }
            }
            break;
    }
}