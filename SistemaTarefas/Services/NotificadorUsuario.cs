using System;
using System.Collections.Generic;
using System.Text;

using SistemaTarefas.Models;

namespace SistemaTarefas.Services;

public class NotificadorUsuario : IObservador
{
    public void Notificar(Tarefa tarefa)
    {
        Console.WriteLine($"[NOTIFICAÇÃO] Tarefa '{tarefa.Titulo}' mudou para {tarefa.Status}");
    }
}

