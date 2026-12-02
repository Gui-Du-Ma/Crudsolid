using System.Collections.Generic;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Interfaces
{
    /// <summary>
    /// OCP (Open/Closed Principle): Abstração para cálculo de tarifas mensais da conta e de seus serviços N:N.
    /// Novas políticas de tarifação (ex.: TarifaPadraoCalculator, TarifaVipCalculator, TarifaPromocionalCalculator)
    /// podem ser adicionadas sem modificar o ContaService ou os Controllers.
    /// </summary>
    public interface ITarifaCalculator
    {
        string NomeRegra { get; }
        decimal CalcularTotalMensal(ContaCorrente conta, IEnumerable<ContaServico> servicosVinculados);
    }
}
