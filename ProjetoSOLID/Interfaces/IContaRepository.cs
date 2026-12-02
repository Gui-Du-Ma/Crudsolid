using System.Collections.Generic;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Interfaces
{
    /// <summary>
    /// ISP & DIP: Interface segregada dedicada exclusivamente ao acesso a dados de ContaCorrente.
    /// </summary>
    public interface IContaRepository
    {
        void Adicionar(ContaCorrente conta);
        void Atualizar(ContaCorrente conta);
        void Remover(int id);
        ContaCorrente ObterPorId(int id);
        ContaCorrente ObterPorNumero(string numeroConta);
        List<ContaCorrente> ListarTodas();
        List<ContaCorrente> ListarPorCliente(int clienteId);
    }
}
