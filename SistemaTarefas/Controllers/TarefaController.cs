using System;
using System.Collections.Generic;
using System.Text;

using SistemaTarefas.Models;
using SistemaTarefas.Repositories;
using SistemaTarefas.Services;

namespace SistemaTarefas.Controllers;

public class TarefaController
{
    private readonly RepositorioTarefas _repoTarefas;

    public TarefaController(RepositorioTarefas repoTarefas)
    {
        _repoTarefas = repoTarefas;
    }

    public Tarefa Criar(string titulo, string descricao, Usuario? responsavel)
    {
        var tarefa = _repoTarefas.Criar(titulo, descricao, responsavel);

        // aplica observer
        tarefa.RegistrarObservador(new NotificadorUsuario());

        return tarefa;
    }

    public List<Tarefa> Listar() => _repoTarefas.Listar();

    public bool AlterarStatus(int id, StatusTarefa novoStatus)
    {
        var tarefa = _repoTarefas.BuscarPorId(id);
        if (tarefa == null) return false;

        tarefa.AlterarStatus(novoStatus);
        return true;
    }
}

