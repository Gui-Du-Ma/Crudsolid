using System;

namespace ProjetoSOLID.Models
{
    /// <summary>
    /// Entidade que representa um cliente correntista do banco.
    /// SRP: Responsável exclusivamente pelos dados cadastrais do cliente.
    /// </summary>
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;

        public Cliente() { }

        public Cliente(int id, string nome, string cpf, string email, string telefone)
        {
            Id = id;
            Nome = nome ?? string.Empty;
            Cpf = cpf ?? string.Empty;
            Email = email ?? string.Empty;
            Telefone = telefone ?? string.Empty;
        }

        public override string ToString()
        {
            return $"{Nome} ({Cpf})";
        }
    }
}
