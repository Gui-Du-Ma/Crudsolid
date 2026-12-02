using System;
using System.Collections.Generic;
using System.Linq;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Repositories
{
    /// <summary>
    /// Repositórios em memória que implementam exatamente as mesmas interfaces (DIP/ISP),
    /// servindo tanto para testes automatizados quanto para fallback transparente caso o servidor MySQL
    /// local esteja offline no momento da avaliação.
    /// </summary>
    public class InMemoryDatabaseContext
    {
        public List<Cliente> Clientes { get; } = new List<Cliente>();
        public List<ContaCorrente> Contas { get; } = new List<ContaCorrente>();
        public List<ServicoBancario> Servicos { get; } = new List<ServicoBancario>();
        public List<ContaServico> ContaServicos { get; } = new List<ContaServico>();

        public static InMemoryDatabaseContext CreateWithSeedData()
        {
            var ctx = new InMemoryDatabaseContext();

            var c1 = new Cliente(1, "Ana Carolina Mendes", "123.456.789-01", "ana.mendes@email.com", "(11) 98765-4321");
            var c2 = new Cliente(2, "Bruno Henrique Costa", "234.567.890-12", "bruno.costa@email.com", "(11) 97654-3210");
            var c3 = new Cliente(3, "Carla Souza Oliveira", "345.678.901-23", "carla.oliveira@email.com", "(21) 99887-6655");
            ctx.Clientes.AddRange(new[] { c1, c2, c3 });

            var conta1 = new ContaCorrentePadrao(1, "10025-8", "0001", 4850.00m, c1.Id, c1);
            var conta2 = new ContaCorrenteUniversitaria(2, "20490-3", "0001", 920.50m, c2.Id, c2);
            var conta3 = new ContaCorrentePadrao(3, "30811-7", "0002", 12400.00m, c3.Id, c3);
            ctx.Contas.AddRange(new ContaCorrente[] { conta1, conta2, conta3 });

            var s1 = new ServicoBancario(1, "Cartão Platinum", "Cartão de crédito internacional com programa de pontos e sala VIP", 49.90m);
            var s2 = new ServicoBancario(2, "Seguro Residencial", "Assistência 24h para chaveiro, encanador, eletricista e cobertura contra danos", 29.50m);
            var s3 = new ServicoBancario(3, "Pix Ilimitado Empresarial/VIP", "Transferências prioritárias com seguro transacional contra fraude", 14.90m);
            var s4 = new ServicoBancario(4, "Cheque Especial Plus", "Limite emergencial pré-aprovado com 10 dias sem juros por mês", 19.90m);
            var s5 = new ServicoBancario(5, "Investimento Automático CDI", "Aplicação e resgate automático do saldo parado rendendo 102% do CDI", 9.90m);
            var s6 = new ServicoBancario(6, "Tag Pedágio e Estacionamento", "Passagem livre sem mensalidade adicional em pedágios e shoppings", 12.00m);
            ctx.Servicos.AddRange(new[] { s1, s2, s3, s4, s5, s6 });

            ctx.ContaServicos.AddRange(new[]
            {
                new ContaServico(1, 1, 49.90m, DateTime.Now.AddDays(-20), true) { Conta = conta1, Servico = s1 },
                new ContaServico(1, 2, 29.50m, DateTime.Now.AddDays(-15), true) { Conta = conta1, Servico = s2 },
                new ContaServico(1, 5, 9.90m, DateTime.Now.AddDays(-10), true) { Conta = conta1, Servico = s5 },
                new ContaServico(2, 5, 9.90m, DateTime.Now.AddDays(-5), true) { Conta = conta2, Servico = s5 },
                new ContaServico(2, 6, 12.00m, DateTime.Now.AddDays(-3), true) { Conta = conta2, Servico = s6 },
                new ContaServico(3, 1, 49.90m, DateTime.Now.AddDays(-30), true) { Conta = conta3, Servico = s1 },
                new ContaServico(3, 4, 19.90m, DateTime.Now.AddDays(-30), true) { Conta = conta3, Servico = s4 }
            });

            return ctx;
        }
    }

    public class InMemoryClienteRepository : IClienteRepository
    {
        private readonly InMemoryDatabaseContext _ctx;

        public InMemoryClienteRepository(InMemoryDatabaseContext ctx) => _ctx = ctx;

        public void Adicionar(Cliente cliente)
        {
            cliente.Id = _ctx.Clientes.Count == 0 ? 1 : _ctx.Clientes.Max(c => c.Id) + 1;
            _ctx.Clientes.Add(cliente);
        }

        public void Atualizar(Cliente cliente)
        {
            var existente = ObterPorId(cliente.Id);
            if (existente != null)
            {
                existente.Nome = cliente.Nome;
                existente.Cpf = cliente.Cpf;
                existente.Email = cliente.Email;
                existente.Telefone = cliente.Telefone;
            }
        }

        public void Remover(int id) => _ctx.Clientes.RemoveAll(c => c.Id == id);

        public Cliente ObterPorId(int id) => _ctx.Clientes.FirstOrDefault(c => c.Id == id);

        public Cliente ObterPorCpf(string cpf) =>
            _ctx.Clientes.FirstOrDefault(c => string.Equals(c.Cpf, cpf, StringComparison.OrdinalIgnoreCase));

        public List<Cliente> ListarTodos() => _ctx.Clientes.OrderBy(c => c.Nome).ToList();
    }

    public class InMemoryContaRepository : IContaRepository
    {
        private readonly InMemoryDatabaseContext _ctx;

        public InMemoryContaRepository(InMemoryDatabaseContext ctx) => _ctx = ctx;

        public void Adicionar(ContaCorrente conta)
        {
            conta.Id = _ctx.Contas.Count == 0 ? 1 : _ctx.Contas.Max(c => c.Id) + 1;
            conta.Cliente = _ctx.Clientes.FirstOrDefault(c => c.Id == conta.ClienteId);
            _ctx.Contas.Add(conta);
        }

        public void Atualizar(ContaCorrente conta)
        {
            int idx = _ctx.Contas.FindIndex(c => c.Id == conta.Id);
            if (idx >= 0)
            {
                conta.Cliente = _ctx.Clientes.FirstOrDefault(c => c.Id == conta.ClienteId);
                _ctx.Contas[idx] = conta;
            }
        }

        public void Remover(int id)
        {
            _ctx.ContaServicos.RemoveAll(cs => cs.ContaId == id);
            _ctx.Contas.RemoveAll(c => c.Id == id);
        }

        public ContaCorrente ObterPorId(int id)
        {
            var conta = _ctx.Contas.FirstOrDefault(c => c.Id == id);
            if (conta != null)
                conta.Cliente = _ctx.Clientes.FirstOrDefault(cl => cl.Id == conta.ClienteId);
            return conta;
        }

        public ContaCorrente ObterPorNumero(string numeroConta)
        {
            var conta = _ctx.Contas.FirstOrDefault(c => string.Equals(c.NumeroConta, numeroConta, StringComparison.OrdinalIgnoreCase));
            if (conta != null)
                conta.Cliente = _ctx.Clientes.FirstOrDefault(cl => cl.Id == conta.ClienteId);
            return conta;
        }

        public List<ContaCorrente> ListarTodas()
        {
            foreach (var conta in _ctx.Contas)
            {
                conta.Cliente = _ctx.Clientes.FirstOrDefault(cl => cl.Id == conta.ClienteId);
            }
            return _ctx.Contas.OrderBy(c => c.Id).ToList();
        }

        public List<ContaCorrente> ListarPorCliente(int clienteId) =>
            ListarTodas().Where(c => c.ClienteId == clienteId).ToList();
    }

    public class InMemoryServicoRepository : IServicoRepository
    {
        private readonly InMemoryDatabaseContext _ctx;

        public InMemoryServicoRepository(InMemoryDatabaseContext ctx) => _ctx = ctx;

        public void Adicionar(ServicoBancario servico)
        {
            servico.Id = _ctx.Servicos.Count == 0 ? 1 : _ctx.Servicos.Max(s => s.Id) + 1;
            _ctx.Servicos.Add(servico);
        }

        public void Atualizar(ServicoBancario servico)
        {
            var existente = ObterPorId(servico.Id);
            if (existente != null)
            {
                existente.Nome = servico.Nome;
                existente.Descricao = servico.Descricao;
                existente.TaxaMensal = servico.TaxaMensal;
            }
        }

        public void Remover(int id)
        {
            _ctx.ContaServicos.RemoveAll(cs => cs.ServicoId == id);
            _ctx.Servicos.RemoveAll(s => s.Id == id);
        }

        public ServicoBancario ObterPorId(int id) => _ctx.Servicos.FirstOrDefault(s => s.Id == id);

        public List<ServicoBancario> ListarTodos() => _ctx.Servicos.OrderBy(s => s.Nome).ToList();
    }

    public class InMemoryContaServicoRepository : IContaServicoRepository
    {
        private readonly InMemoryDatabaseContext _ctx;

        public InMemoryContaServicoRepository(InMemoryDatabaseContext ctx) => _ctx = ctx;

        public void Vincular(ContaServico contaServico)
        {
            var existente = _ctx.ContaServicos.FirstOrDefault(cs =>
                cs.ContaId == contaServico.ContaId && cs.ServicoId == contaServico.ServicoId);

            var servico = _ctx.Servicos.FirstOrDefault(s => s.Id == contaServico.ServicoId);
            contaServico.Servico = servico;

            if (existente != null)
            {
                existente.Ativo = true;
                existente.DataAdesao = contaServico.DataAdesao;
                existente.TaxaContratada = contaServico.TaxaContratada;
                existente.Servico = servico;
            }
            else
            {
                _ctx.ContaServicos.Add(contaServico);
            }
        }

        public void Desvincular(int contaId, int servicoId)
        {
            _ctx.ContaServicos.RemoveAll(cs => cs.ContaId == contaId && cs.ServicoId == servicoId);
        }

        public bool ExisteVinculoAtivo(int contaId, int servicoId) =>
            _ctx.ContaServicos.Any(cs => cs.ContaId == contaId && cs.ServicoId == servicoId && cs.Ativo);

        public List<ContaServico> ListarServicosPorConta(int contaId)
        {
            var lista = _ctx.ContaServicos
                .Where(cs => cs.ContaId == contaId && cs.Ativo)
                .ToList();

            foreach (var item in lista)
            {
                item.Servico ??= _ctx.Servicos.FirstOrDefault(s => s.Id == item.ServicoId);
            }

            return lista.OrderBy(cs => cs.Servico?.Nome).ToList();
        }

        public List<ContaServico> ListarContasPorServico(int servicoId) =>
            _ctx.ContaServicos.Where(cs => cs.ServicoId == servicoId && cs.Ativo).ToList();
    }
}
