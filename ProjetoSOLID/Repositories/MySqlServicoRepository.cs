using System;
using System.Collections.Generic;
using MySqlConnector;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Repositories
{
    /// <summary>
    /// SRP: Responsável exclusivamente pelo acesso a dados do catálogo de Serviços Bancários no MySQL.
    /// </summary>
    public class MySqlServicoRepository : IServicoRepository
    {
        private readonly MySqlConnectionFactory _connectionFactory;

        public MySqlServicoRepository(MySqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public void Adicionar(ServicoBancario servico)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                INSERT INTO servicos (nome, descricao, taxa_mensal)
                VALUES (@nome, @descricao, @taxa_mensal);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", servico.Nome);
            cmd.Parameters.AddWithValue("@descricao", servico.Descricao);
            cmd.Parameters.AddWithValue("@taxa_mensal", servico.TaxaMensal);

            servico.Id = Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Atualizar(ServicoBancario servico)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                UPDATE servicos
                SET nome = @nome, descricao = @descricao, taxa_mensal = @taxa_mensal
                WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", servico.Id);
            cmd.Parameters.AddWithValue("@nome", servico.Nome);
            cmd.Parameters.AddWithValue("@descricao", servico.Descricao);
            cmd.Parameters.AddWithValue("@taxa_mensal", servico.TaxaMensal);

            cmd.ExecuteNonQuery();
        }

        public void Remover(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = "DELETE FROM servicos WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public ServicoBancario ObterPorId(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = "SELECT id, nome, descricao, taxa_mensal FROM servicos WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapearServico(reader);
            }
            return null;
        }

        public List<ServicoBancario> ListarTodos()
        {
            var lista = new List<ServicoBancario>();
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = "SELECT id, nome, descricao, taxa_mensal FROM servicos ORDER BY nome;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapearServico(reader));
            }
            return lista;
        }

        private static ServicoBancario MapearServico(MySqlDataReader reader)
        {
            return new ServicoBancario(
                reader.GetInt32("id"),
                reader.GetString("nome"),
                reader.GetString("descricao"),
                reader.GetDecimal("taxa_mensal")
            );
        }
    }
}
