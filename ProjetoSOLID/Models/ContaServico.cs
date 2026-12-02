using System;

namespace ProjetoSOLID.Models
{
    /// <summary>
    /// Entidade associativa do relacionamento Muitos-para-Muitos (N:N) entre ContaCorrente e ServicoBancario.
    /// Registra qual conta contratou qual serviço, a data de adesão, a taxa mensal contratada e se o vínculo está ativo.
    /// </summary>
    public class ContaServico
    {
        public int ContaId { get; set; }
        public ContaCorrente Conta { get; set; }
        public int ServicoId { get; set; }
        public ServicoBancario Servico { get; set; }
        public DateTime DataAdesao { get; set; } = DateTime.Now;
        public decimal TaxaContratada { get; set; }
        public bool Ativo { get; set; } = true;

        public ContaServico() { }

        public ContaServico(int contaId, int servicoId, decimal taxaContratada, DateTime? dataAdesao = null, bool ativo = true)
        {
            ContaId = contaId;
            ServicoId = servicoId;
            TaxaContratada = taxaContratada;
            DataAdesao = dataAdesao ?? DateTime.Now;
            Ativo = ativo;
        }
    }
}
