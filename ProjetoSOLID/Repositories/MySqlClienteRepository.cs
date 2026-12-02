using System;
using System.Collections.Generic;
using MySqlConnector;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Repositories
{
    /// <summary>
    /// SRP: Responsável exclusivamente pela persistência de Clientes no MySQL.
    /// </summary>
    public class MySqlClienteRepository : IClienteRepository
    {
        private readonly MySqlConnectionFactory _connectionFactory;

        public MySqlClienteRepository(MySqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public void Adicionar(Cliente cliente)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                INSERT INTO clientes (nome, cpf, email, telefone)
                VALUES (@nome, @cpf, @email, @telefone);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", cliente.Nome);
            cmd.Parameters.AddWithValue("@cpf", cliente.Cpf);
            cmd.Parameters.AddWithValue("@email", cliente.Email);
            cmd.Parameters.AddWithValue("@telefone", cliente.Telefone);

            cliente.Id = Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Atualizar(Cliente cliente)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                UPDATE clientes
                SET nome = @nome, cpf = @cpf, email = @email, telefone = @telefone
                WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", cliente.Id);
            cmd.Parameters.AddWithValue("@nome", cliente.Nome);
            cmd.Parameters.AddWithValue("@cpf", cliente.Cpf);
            cmd.Parameters.AddWithValue("@email", cliente.Email);
            cmd.Parameters.AddWithValue("@telefone", cliente.Telefone);

            cmd.ExecuteNonQuery();
        }

        public void Remover(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = "DELETE FROM clientes WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public Cliente ObterPorId(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = "SELECT id, nome, cpf, email, telefone FROM clientes WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapearCliente(reader);
            }
            return null;
        }

        public Cliente ObterPorCpf(string cpf)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = "SELECT id, nome, cpf, email, telefone FROM clientes WHERE cpf = @cpf;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cpf", cpf);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapearCliente(reader);
            }
            return null;
        }

        public List<Cliente> ListarTodos()
        {
            var lista = new List<Cliente>();
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = "SELECT id, nome, cpf, email, telefone FROM clientes ORDER BY nome;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapearCliente(reader));
            }
            return lista;
        }

        private static Cliente MapearCliente(MySqlDataReader reader)
        {
            return new Cliente(
                reader.GetInt32("id"),
                reader.GetString("nome"),
                reader.GetString("cpf"),
                reader.GetString("email"),
                reader.GetString("telefone")
            );
        }
    }
}
