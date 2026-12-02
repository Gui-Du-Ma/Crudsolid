using System;
using System.Collections.Generic;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;
using ProjetoSOLID.Services;

namespace ProjetoSOLID.Controllers
{
    /// <summary>
    /// Controller MVC de Contas Correntes e Operações Financeiras.
    /// DIP: Recebe IContaRepository e ContaService via construtor.
    /// </summary>
    public class ContaController
    {
        private readonly IContaRepository _contaRepository;
        private readonly ContaService _contaService;

        public ContaController(IContaRepository contaRepository, ContaService contaService)
        {
            _contaRepository = contaRepository ?? throw new ArgumentNullException(nameof(contaRepository));
            _contaService = contaService ?? throw new ArgumentNullException(nameof(contaService));
        }

        public List<ContaCorrente> ListarTodas() => _contaRepository.ListarTodas();

        public ContaCorrente ObterPorId(int id) => _contaRepository.ObterPorId(id);

        public ContaCorrente CriarConta(string numeroConta, string agencia, decimal saldoInicial, int clienteId, string tipoConta) =>
            _contaService.CriarConta(numeroConta, agencia, saldoInicial, clienteId, tipoConta);

        public void AtualizarConta(int id, string numeroConta, string agencia, int clienteId, string tipoConta) =>
            _contaService.AtualizarConta(id, numeroConta, agencia, clienteId, tipoConta);

        public void RemoverConta(int id) => _contaService.RemoverConta(id);

        public ContaCorrente Depositar(int contaId, decimal valor) => _contaService.Depositar(contaId, valor);

        public ContaCorrente Sacar(int contaId, decimal valor) => _contaService.Sacar(contaId, valor);

        public decimal CalcularTarifaTotal(int contaId) => _contaService.CalcularTarifaTotalConta(contaId);
    }
}
