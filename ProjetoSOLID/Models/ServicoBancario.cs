namespace ProjetoSOLID.Models
{
    /// <summary>
    /// Representa um serviço ou pacote bancário disponível no catálogo do banco
    /// (ex.: Cartão Platinum, Seguro Residencial, Pix Ilimitado, Cheque Especial, Investimento Automático).
    /// </summary>
    public class ServicoBancario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal TaxaMensal { get; set; }

        public ServicoBancario() { }

        public ServicoBancario(int id, string nome, string descricao, decimal taxaMensal)
        {
            Id = id;
            Nome = nome ?? string.Empty;
            Descricao = descricao ?? string.Empty;
            TaxaMensal = taxaMensal;
        }

        public override string ToString()
        {
            return $"{Nome} - R$ {TaxaMensal:N2}/mês";
        }
    }
}
