using System;
using System.Collections.Generic;
using System.Text;

using SistemaTarefas.Models;
using SistemaTarefas.Factories;

namespace SistemaTarefas.Repositories;

public class RepositorioTarefas
{
    private readonly List<Tarefa> _tarefas = new();
    private int _idAtual = 1;

    public Tarefa Criar(string t, string d, Usuario? r)
    {
        var tarefa = TarefaFactory.Criar(_idAtual++, t, d, r);
        _tarefas.Add(tarefa);
        return tarefa;
    }

    public List<Tarefa> Listar() => _tarefas;

    public Tarefa? BuscarPorId(int id)
    {
        return _tarefas.FirstOrDefault(t => t.Id == id);
    }
}

