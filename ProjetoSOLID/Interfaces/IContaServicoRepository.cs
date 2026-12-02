using System.Collections.Generic;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Interfaces
{
    /// <summary>
    /// ISP & DIP: Interface segregada especificamente para gerenciar a tabela associativa N:N (ContaServico).
    /// </summary>
    public interface IContaServicoRepository
    {
        void Vincular(ContaServico contaServico);
        void Desvincular(int contaId, int servicoId);
        bool ExisteVinculoAtivo(int contaId, int servicoId);
        List<ContaServico> ListarServicosPorConta(int contaId);
        List<ContaServico> ListarContasPorServico(int servicoId);
    }
}
