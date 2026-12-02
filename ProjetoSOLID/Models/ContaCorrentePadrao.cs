namespace ProjetoSOLID.Models
{
    /// <summary>
    /// Conta Corrente Padrão.
    /// LSP: Pode substituir ContaCorrente em qualquer operação mantendo todas as garantias da classe base.
    /// </summary>
    public class ContaCorrentePadrao : ContaCorrente
    {
        public override string TipoConta => "Padrao";

        public override decimal TaxaManutencaoBase => 15.00m;

        public override decimal PercentualDescontoServicos => 0.00m;

        public ContaCorrentePadrao() : base() { }

        public ContaCorrentePadrao(int id, string numeroConta, string agencia, decimal saldoInicial, int clienteId, Cliente cliente = null)
            : base(id, numeroConta, agencia, saldoInicial, clienteId, cliente)
        {
        }
    }
}
