using System;
using System.Collections.Generic;
using System.Text;

using SistemaTarefas.Services;

namespace SistemaTarefas.Models;

public class Tarefa : IObservavel
{
    private readonly List<IObservador> _observadores = new();

    public int Id { get; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public Usuario? Responsavel { get; set; }
    public StatusTarefa Status { get; private set; }

    public Tarefa(int id, string titulo, string descricao, Usuario? responsavel)
    {
        Id = id;
        Titulo = titulo;
        Descricao = descricao;
        Responsavel = responsavel;
        Status = StatusTarefa.Pendente;
    }

    public void AlterarStatus(StatusTarefa novoStatus)
    {
        Status = novoStatus;
        NotificarObservadores();
    }

    public void RegistrarObservador(IObservador observador)
    {
        _observadores.Add(observador);
    }

    public void NotificarObservadores()
    {
        foreach (var o in _observadores)
            o.Notificar(this);
    }

    public override string ToString()
    {
        return $"{Id} - {Titulo} [{Status}] (Resp: {Responsavel?.Nome ?? "Ninguém"})";
    }
}
