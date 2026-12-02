using System;
using System.Collections.Generic;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;
using ProjetoSOLID.Services;

namespace ProjetoSOLID.Controllers
{
    /// <summary>
    /// Controller MVC de Serviços Bancários e do relacionamento N:N (Conta <-> Serviço).
    /// DIP: Recebe IServicoRepository, IContaServicoRepository e ContaService via injeção de dependência.
    /// </summary>
    public class ServicoController
    {
        private readonly IServicoRepository _servicoRepository;
        private readonly IContaServicoRepository _contaServicoRepository;
        private readonly ContaService _contaService;

        public ServicoController(
            IServicoRepository servicoRepository,
            IContaServicoRepository contaServicoRepository,
            ContaService contaService)
        {
            _servicoRepository = servicoRepository ?? throw new ArgumentNullException(nameof(servicoRepository));
            _contaServicoRepository = contaServicoRepository ?? throw new ArgumentNullException(nameof(contaServicoRepository));
            _contaService = contaService ?? throw new ArgumentNullException(nameof(contaService));
        }

        public List<ServicoBancario> ListarCatalogo() => _servicoRepository.ListarTodos();

        public List<ServicoBancario> ListarDisponiveisParaConta(int contaId) =>
            _contaService.ListarServicosDisponiveisParaConta(contaId);

        public List<ContaServico> ListarContratadosPorConta(int contaId) =>
            _contaService.ListarServicosContratados(contaId);

        public List<ContaServico> ListarContasPorServico(int servicoId) =>
            _contaServicoRepository.ListarContasPorServico(servicoId);

        public ContaServico VincularServico(int contaId, int servicoId) =>
            _contaService.VincularServico(contaId, servicoId);

        public void DesvincularServico(int contaId, int servicoId) =>
            _contaService.DesvincularServico(contaId, servicoId);

        public ServicoBancario CadastrarNovoServicoCatalogo(string nome, string descricao, decimal taxaMensal)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do serviço bancário é obrigatório.");
            if (taxaMensal < 0)
                throw new ArgumentException("A taxa mensal não pode ser negativa.");

            var novo = new ServicoBancario(0, nome.Trim(), descricao?.Trim() ?? string.Empty, taxaMensal);
            _servicoRepository.Adicionar(novo);
            return novo;
        }

        public decimal CalcularTarifaTotalConta(int contaId) =>
            _contaService.CalcularTarifaTotalConta(contaId);

        public string ObterNomeRegraTarifa() => _contaService.TarifaCalculator.NomeRegra;

        public void AlterarCalculadoraTarifa(ITarifaCalculator calculator) =>
            _contaService.AlterarCalculadoraTarifa(calculator);
    }
}
