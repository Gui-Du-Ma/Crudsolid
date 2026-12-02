using System.Collections.Generic;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Interfaces
{
    /// <summary>
    /// ISP & DIP: Interface segregada para o catálogo de Serviços Bancários.
    /// </summary>
    public interface IServicoRepository
    {
        void Adicionar(ServicoBancario servico);
        void Atualizar(ServicoBancario servico);
        void Remover(int id);
        ServicoBancario ObterPorId(int id);
        List<ServicoBancario> ListarTodos();
    }
}
