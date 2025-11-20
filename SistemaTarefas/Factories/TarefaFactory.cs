using System;
using System.Collections.Generic;
using System.Text;

using SistemaTarefas.Models;

namespace SistemaTarefas.Factories;

public static class TarefaFactory
{
    public static Tarefa Criar(int id, string titulo, string descricao, Usuario? responsavel)
    {
        return new Tarefa(id, titulo, descricao, responsavel);
    }
}

