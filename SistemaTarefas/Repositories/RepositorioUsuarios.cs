using System;
using System.Collections.Generic;
using System.Text;

using SistemaTarefas.Models;

namespace SistemaTarefas.Repositories;

public class RepositorioUsuarios
{
    private readonly List<Usuario> _usuarios = new();
    private int _idAtual = 1;

    public Usuario Criar(string nome)
    {
        var usuario = new Usuario(_idAtual++, nome);
        _usuarios.Add(usuario);
        return usuario;
    }

    public List<Usuario> Listar() => _usuarios;

    public Usuario? BuscarPorId(int id)
    {
        return _usuarios.FirstOrDefault(u => u.Id == id);
    }
}
