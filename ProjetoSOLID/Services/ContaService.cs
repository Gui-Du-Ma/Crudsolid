using System;
using System.Collections.Generic;
using System.Linq;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Services
{
    /// <summary>
    /// SRP: Centraliza todas as regras de negócio de clientes, contas correntes, operações financeiras
    /// e vínculos N:N de serviços bancários.
    /// DIP: Depende exclusivamente de abstrações (interfaces), nunca de classes concretas de MySQL.
    /// </summary>
    public class ContaService
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IContaRepository _contaRepository;
        private readonly IServicoRepository _servicoRepository;
        private readonly IContaServicoRepository _contaServicoRepository;
        private ITarifaCalculator _tarifaCalculator;

        public ContaService(
            IClienteRepository clienteRepository,
            IContaRepository contaRepository,
            IServicoRepository servicoRepository,
            IContaServicoRepository contaServicoRepository,
            ITarifaCalculator tarifaCalculator)
        {
            _clienteRepository = clienteRepository ?? throw new ArgumentNullException(nameof(clienteRepository));
            _contaRepository = contaRepository ?? throw new ArgumentNullException(nameof(contaRepository));
            _servicoRepository = servicoRepository ?? throw new ArgumentNullException(nameof(servicoRepository));
            _contaServicoRepository = contaServicoRepository ?? throw new ArgumentNullException(nameof(contaServicoRepository));
            _tarifaCalculator = tarifaCalculator ?? throw new ArgumentNullException(nameof(tarifaCalculator));
        }

        public ITarifaCalculator TarifaCalculator => _tarifaCalculator;

        public void AlterarCalculadoraTarifa(ITarifaCalculator novaCalculadora)
        {
            _tarifaCalculator = novaCalculadora ?? throw new ArgumentNullException(nameof(novaCalculadora));
        }

        // ====================================================================
        // Regras de Negócio: Clientes
        // ====================================================================

        public Cliente CadastrarCliente(string nome, string cpf, string email, string telefone)
        {
            ValidarDadosCliente(nome, cpf, email, telefone);

            var existente = _clienteRepository.ObterPorCpf(cpf.Trim());
            if (existente != null)
                throw new InvalidOperationException($"Já existe um cliente cadastrado com o CPF '{cpf}'.");

            var novo = new Cliente(0, nome.Trim(), cpf.Trim(), email.Trim(), telefone.Trim());
            _clienteRepository.Adicionar(novo);
            return novo;
        }

        public void AtualizarCliente(Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentNullException(nameof(cliente));

            ValidarDadosCliente(cliente.Nome, cliente.Cpf, cliente.Email, cliente.Telefone);

            var existenteCpf = _clienteRepository.ObterPorCpf(cliente.Cpf.Trim());
            if (existenteCpf != null && existenteCpf.Id != cliente.Id)
                throw new InvalidOperationException($"O CPF '{cliente.Cpf}' já pertence a outro cliente cadastrado.");

            _clienteRepository.Atualizar(cliente);
        }

        public void RemoverCliente(int clienteId)
        {
            var contasDoCliente = _contaRepository.ListarPorCliente(clienteId);
            if (contasDoCliente.Any())
                throw new InvalidOperationException("Não é permitido excluir um cliente que possui contas correntes vinculadas.");

            _clienteRepository.Remover(clienteId);
        }

        private static void ValidarDadosCliente(string nome, string cpf, string email, string telefone)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do cliente é obrigatório.");
            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("O CPF do cliente é obrigatório.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("O e-mail do cliente é obrigatório.");
            if (string.IsNullOrWhiteSpace(telefone))
                throw new ArgumentException("O telefone do cliente é obrigatório.");
        }

        // ====================================================================
        // Regras de Negócio: Contas Correntes e Operações (LSP)
        // ====================================================================

        public ContaCorrente CriarConta(string numeroConta, string agencia, decimal saldoInicial, int clienteId, string tipoConta)
        {
            if (string.IsNullOrWhiteSpace(numeroConta))
                throw new ArgumentException("O número da conta é obrigatório.");
            if (string.IsNullOrWhiteSpace(agencia))
                throw new ArgumentException("A agência é obrigatória.");
            if (saldoInicial < 0)
                throw new ArgumentException("O saldo inicial não pode ser negativo.");

            var cliente = _clienteRepository.ObterPorId(clienteId)
                ?? throw new InvalidOperationException("O cliente selecionado não foi encontrado.");

            var contaExistente = _contaRepository.ObterPorNumero(numeroConta.Trim());
            if (contaExistente != null)
                throw new InvalidOperationException($"Já existe uma conta cadastrada com o número '{numeroConta}'.");

            ContaCorrente novaConta = CriarInstanciaConta(0, numeroConta.Trim(), agencia.Trim(), saldoInicial, cliente.Id, cliente, tipoConta);
            _contaRepository.Adicionar(novaConta);
            return novaConta;
        }

        public void AtualizarConta(int id, string numeroConta, string agencia, int clienteId, string tipoConta)
        {
            var atual = _contaRepository.ObterPorId(id)
                ?? throw new InvalidOperationException("Conta corrente não encontrada.");

            if (string.IsNullOrWhiteSpace(numeroConta))
                throw new ArgumentException("O número da conta é obrigatório.");
            if (string.IsNullOrWhiteSpace(agencia))
                throw new ArgumentException("A agência é obrigatória.");

            var existenteNumero = _contaRepository.ObterPorNumero(numeroConta.Trim());
            if (existenteNumero != null && existenteNumero.Id != id)
                throw new InvalidOperationException($"Já existe outra conta com o número '{numeroConta}'.");

            var cliente = _clienteRepository.ObterPorId(clienteId)
                ?? throw new InvalidOperationException("Cliente não encontrado.");

            ContaCorrente contaAtualizada = CriarInstanciaConta(id, numeroConta.Trim(), agencia.Trim(), atual.Saldo, cliente.Id, cliente, tipoConta);
            _contaRepository.Atualizar(contaAtualizada);
        }

        public void RemoverConta(int contaId)
        {
            var conta = _contaRepository.ObterPorId(contaId)
                ?? throw new InvalidOperationException("Conta corrente não encontrada.");

            _contaRepository.Remover(conta.Id);
        }

        public ContaCorrente Depositar(int contaId, decimal valor)
        {
            var conta = _contaRepository.ObterPorId(contaId)
                ?? throw new InvalidOperationException("Conta corrente não encontrada.");

            conta.Depositar(valor);
            _contaRepository.Atualizar(conta);
            return conta;
        }

        public ContaCorrente Sacar(int contaId, decimal valor)
        {
            var conta = _contaRepository.ObterPorId(contaId)
                ?? throw new InvalidOperationException("Conta corrente não encontrada.");

            conta.Sacar(valor);
            _contaRepository.Atualizar(conta);
            return conta;
        }

        public static ContaCorrente CriarInstanciaConta(int id, string numeroConta, string agencia, decimal saldo, int clienteId, Cliente cliente, string tipoConta)
        {
            if (string.Equals(tipoConta, "Universitaria", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(tipoConta, "Universitária", StringComparison.OrdinalIgnoreCase))
            {
                return new ContaCorrenteUniversitaria(id, numeroConta, agencia, saldo, clienteId, cliente);
            }

            return new ContaCorrentePadrao(id, numeroConta, agencia, saldo, clienteId, cliente);
        }

        // ====================================================================
        // Regras de Negócio: Relacionamento N:N (Conta <-> Serviços Bancários)
        // ====================================================================

        public ContaServico VincularServico(int contaId, int servicoId)
        {
            var conta = _contaRepository.ObterPorId(contaId)
                ?? throw new InvalidOperationException("Conta corrente não encontrada.");

            var servico = _servicoRepository.ObterPorId(servicoId)
                ?? throw new InvalidOperationException("Serviço bancário não encontrado.");

            if (_contaServicoRepository.ExisteVinculoAtivo(contaId, servicoId))
                throw new InvalidOperationException($"O serviço '{servico.Nome}' já está vinculado a esta conta corrente.");

            var vinculo = new ContaServico(conta.Id, servico.Id, servico.TaxaMensal, DateTime.Now, true)
            {
                Conta = conta,
                Servico = servico
            };

            _contaServicoRepository.Vincular(vinculo);
            return vinculo;
        }

        public void DesvincularServico(int contaId, int servicoId)
        {
            if (!_contaServicoRepository.ExisteVinculoAtivo(contaId, servicoId))
                throw new InvalidOperationException("Este serviço não está vinculado à conta selecionada.");

            _contaServicoRepository.Desvincular(contaId, servicoId);
        }

        public List<ContaServico> ListarServicosContratados(int contaId)
        {
            return _contaServicoRepository.ListarServicosPorConta(contaId);
        }

        public List<ServicoBancario> ListarServicosDisponiveisParaConta(int contaId)
        {
            var todos = _servicoRepository.ListarTodos();
            var contratadosIds = _contaServicoRepository
                .ListarServicosPorConta(contaId)
                .Where(cs => cs.Ativo)
                .Select(cs => cs.ServicoId)
                .ToHashSet();

            return todos.Where(s => !contratadosIds.Contains(s.Id)).ToList();
        }

        public decimal CalcularTarifaTotalConta(int contaId)
        {
            var conta = _contaRepository.ObterPorId(contaId)
                ?? throw new InvalidOperationException("Conta corrente não encontrada.");

            var servicos = _contaServicoRepository.ListarServicosPorConta(contaId);
            return _tarifaCalculator.CalcularTotalMensal(conta, servicos);
        }
    }
}
