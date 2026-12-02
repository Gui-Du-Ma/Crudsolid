using System;
using System.Collections.Generic;
using System.Linq;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Services
{
    /// <summary>
    /// OCP (Open/Closed Principle): Implementação padrão de cálculo de tarifa mensal.
    /// Soma a taxa de manutenção base da conta (respeitando polimorfismo/LSP) e as taxas dos serviços ativos,
    /// aplicando o percentual de desconto da modalidade da conta.
    /// </summary>
    public class TarifaPadraoCalculator : ITarifaCalculator
    {
        public string NomeRegra => "Tarifação Padrão por Modalidade";

        public decimal CalcularTotalMensal(ContaCorrente conta, IEnumerable<ContaServico> servicosVinculados)
        {
            if (conta == null)
                throw new ArgumentNullException(nameof(conta));

            decimal totalServicos = (servicosVinculados ?? Enumerable.Empty<ContaServico>())
                .Where(s => s != null && s.Ativo)
                .Sum(s => s.TaxaContratada > 0 ? s.TaxaContratada : (s.Servico?.TaxaMensal ?? 0m));

            decimal fatorDesconto = 1m - conta.PercentualDescontoServicos;
            decimal servicosComDesconto = Math.Round(totalServicos * fatorDesconto, 2, MidpointRounding.AwayFromZero);

            return conta.TaxaManutencaoBase + servicosComDesconto;
        }
    }

    /// <summary>
    /// OCP (Open/Closed Principle): Segunda implementação de cálculo de tarifa com isenção por saldo investido (VIP).
    /// Demonstra na prática que podemos estender o comportamento de tarifação criando uma nova classe sem alterar
    /// o código de TarifaPadraoCalculator ou ContaService.
    /// </summary>
    public class TarifaVipPorSaldoCalculator : ITarifaCalculator
    {
        private readonly decimal _saldoMinimoIsencao;

        public string NomeRegra => $"Isenção VIP (Saldo >= R$ {_saldoMinimoIsencao:N2})";

        public TarifaVipPorSaldoCalculator(decimal saldoMinimoIsencao = 10000m)
        {
            _saldoMinimoIsencao = saldoMinimoIsencao;
        }

        public decimal CalcularTotalMensal(ContaCorrente conta, IEnumerable<ContaServico> servicosVinculados)
        {
            if (conta == null)
                throw new ArgumentNullException(nameof(conta));

            if (conta.Saldo >= _saldoMinimoIsencao)
                return 0.00m;

            var padrao = new TarifaPadraoCalculator();
            return padrao.CalcularTotalMensal(conta, servicosVinculados);
        }
    }
}
