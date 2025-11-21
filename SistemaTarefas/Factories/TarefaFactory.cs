using System; 
using System; 
using SistemaTarefas.Models;

namespace SistemaTarefas.Factories
{
    public static class TarefaFactory
    {
        public static Tarefa Criar(int id, string titulo, string descricao, Usuario? responsavel)
        {
         
            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException("O título da tarefa é obrigatório.");
            }

            return new Tarefa(id, titulo, descricao, responsavel);
        }
    }
}
