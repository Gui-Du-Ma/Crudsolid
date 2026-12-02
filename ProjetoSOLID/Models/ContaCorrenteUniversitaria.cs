namespace ProjetoSOLID.Models
{
    /// <summary>
    /// Conta Corrente Universitária.
    /// LSP: Substitui perfeitamente ContaCorrente em qualquer fluxo do sistema, mantendo
    /// o mesmo contrato de Depósito e Saque, com isenção de manutenção base e 50% de desconto em serviços.
    /// </summary>
    public class ContaCorrenteUniversitaria : ContaCorrente
    {
        public override string TipoConta => "Universitaria";

        public override decimal TaxaManutencaoBase => 0.00m;

        public override decimal PercentualDescontoServicos => 0.50m;

        public ContaCorrenteUniversitaria() : base() { }

        public ContaCorrenteUniversitaria(int id, string numeroConta, string agencia, decimal saldoInicial, int clienteId, Cliente cliente = null)
            : base(id, numeroConta, agencia, saldoInicial, clienteId, cliente)
        {
        }
    }
}
