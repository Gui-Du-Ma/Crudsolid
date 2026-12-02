using System;
using System.Collections.Generic;

namespace ProjetoSOLID.Models
{
    /// <summary>
    /// Classe base abstrata de Conta Corrente.
    /// LSP (Liskov Substitution Principle): Define invariantes e pré/pós-condições claras para
    /// Depositar e Sacar que todas as subclasses (Padrao e Universitaria) respeitam sem lançar
    /// exceções inesperadas ou violar o contrato de não permitir saldo negativo.
    /// </summary>
    public abstract class ContaCorrente
    {
        public int Id { get; set; }
        public string NumeroConta { get; set; } = string.Empty;
        public string Agencia { get; set; } = "0001";
        public decimal Saldo { get; protected set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public List<ContaServico> ServicosContratados { get; set; } = new List<ContaServico>();

        public abstract string TipoConta { get; }

        /// <summary>
        /// Taxa base administrativa mensal da modalidade da conta.
        /// </summary>
        public abstract decimal TaxaManutencaoBase { get; }

        /// <summary>
        /// Percentual de desconto em pacotes de serviços bancários (0.0 a 1.0).
        /// </summary>
        public abstract decimal PercentualDescontoServicos { get; }

        protected ContaCorrente() { }

        protected ContaCorrente(int id, string numeroConta, string agencia, decimal saldoInicial, int clienteId, Cliente cliente = null)
        {
            if (saldoInicial < 0)
                throw new ArgumentException("O saldo inicial não pode ser negativo.", nameof(saldoInicial));

            Id = id;
            NumeroConta = numeroConta ?? string.Empty;
            Agencia = string.IsNullOrWhiteSpace(agencia) ? "0001" : agencia;
            Saldo = saldoInicial;
            ClienteId = clienteId;
            Cliente = cliente;
        }

        public void DefinirSaldo(decimal saldo)
        {
            if (saldo < 0)
                throw new ArgumentException("O saldo não pode ser negativo.", nameof(saldo));
            Saldo = saldo;
        }

        public virtual void Depositar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do depósito deve ser maior que zero.", nameof(valor));

            Saldo += valor;
        }

        public virtual void Sacar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do saque deve ser maior que zero.", nameof(valor));

            if (valor > Saldo)
                throw new InvalidOperationException("Saldo insuficiente para realizar o saque.");

            Saldo -= valor;
        }

        public string ResumoConta => $"{NumeroConta} (Ag. {Agencia}) - {Cliente?.Nome ?? $"Cliente #{ClienteId}"} [{TipoConta}]";

        public override string ToString() => ResumoConta;
    }
}
