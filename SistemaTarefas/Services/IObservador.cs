using System;
using System.Collections.Generic;
using System.Text;

using SistemaTarefas.Models;

namespace SistemaTarefas.Services;

public interface IObservador
{
    void Notificar(Tarefa tarefa);
}

