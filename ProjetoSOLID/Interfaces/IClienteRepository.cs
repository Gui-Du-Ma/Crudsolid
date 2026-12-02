using System.Collections.Generic;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Interfaces
{
    /// <summary>
    /// ISP (Interface Segregation Principle) & DIP (Dependency Inversion Principle):
    /// Interface segregada apenas com operações de persistência de Cliente.
    /// </summary>
    public interface IClienteRepository
    {
        void Adicionar(Cliente cliente);
        void Atualizar(Cliente cliente);
        void Remover(int id);
        Cliente ObterPorId(int id);
        Cliente ObterPorCpf(string cpf);
        List<Cliente> ListarTodos();
    }
}
