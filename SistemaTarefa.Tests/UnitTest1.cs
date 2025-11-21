using Xunit;
using SistemaTarefas.Models;
using SistemaTarefas.Factories;
using SistemaTarefas.Repositories;
using System;

namespace SistemaTarefas.Tests
{
    public class TestesUnitarios
    {
        [Fact]
        public void Factory_DeveLancarErro_QuandoTituloForVazio()
        {
            Assert.Throws<ArgumentException>(() =>
                TarefaFactory.Criar(1, "", "Descrição qualquer", null)
            );
        }

        [Fact]
        public void Repositorio_DeveGerarIdAutomaticamente()
        {
            var repo = new RepositorioUsuarios();
            var user1 = repo.Criar("João");
            var user2 = repo.Criar("Maria");

            Assert.Equal(1, user1.Id);
            Assert.Equal(2, user2.Id);
        }
    }
}