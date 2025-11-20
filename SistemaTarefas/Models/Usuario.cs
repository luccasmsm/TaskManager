using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaTarefas.Models;

public class Usuario
{
    public int Id { get; }
    public string Nome { get; set; }

    public Usuario(int id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public override string ToString()
    {
        return $"{Id} - {Nome}";
    }
}
