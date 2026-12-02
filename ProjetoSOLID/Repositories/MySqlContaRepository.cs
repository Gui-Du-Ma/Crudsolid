using System;
using System.Collections.Generic;
using MySqlConnector;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Repositories
{
    /// <summary>
    /// SRP: Responsável exclusivamente pela persistência de Contas Correntes no MySQL,
    /// reconstituindo a subclasse correta (ContaCorrentePadrao ou ContaCorrenteUniversitaria)
    /// em conformidade com o LSP.
    /// </summary>
    public class MySqlContaRepository : IContaRepository
    {
        private readonly MySqlConnectionFactory _connectionFactory;

        public MySqlContaRepository(MySqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public void Adicionar(ContaCorrente conta)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                INSERT INTO contas (numero_conta, agencia, saldo, tipo_conta, cliente_id)
                VALUES (@numero_conta, @agencia, @saldo, @tipo_conta, @cliente_id);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@numero_conta", conta.NumeroConta);
            cmd.Parameters.AddWithValue("@agencia", conta.Agencia);
            cmd.Parameters.AddWithValue("@saldo", conta.Saldo);
            cmd.Parameters.AddWithValue("@tipo_conta", conta.TipoConta);
            cmd.Parameters.AddWithValue("@cliente_id", conta.ClienteId);

            conta.Id = Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Atualizar(ContaCorrente conta)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                UPDATE contas
                SET numero_conta = @numero_conta,
                    agencia = @agencia,
                    saldo = @saldo,
                    tipo_conta = @tipo_conta,
                    cliente_id = @cliente_id
                WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", conta.Id);
            cmd.Parameters.AddWithValue("@numero_conta", conta.NumeroConta);
            cmd.Parameters.AddWithValue("@agencia", conta.Agencia);
            cmd.Parameters.AddWithValue("@saldo", conta.Saldo);
            cmd.Parameters.AddWithValue("@tipo_conta", conta.TipoConta);
            cmd.Parameters.AddWithValue("@cliente_id", conta.ClienteId);

            cmd.ExecuteNonQuery();
        }

        public void Remover(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = "DELETE FROM contas WHERE id = @id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public ContaCorrente ObterPorId(int id)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT c.id, c.numero_conta, c.agencia, c.saldo, c.tipo_conta, c.cliente_id,
                       cl.nome AS cliente_nome, cl.cpf AS cliente_cpf, cl.email AS cliente_email, cl.telefone AS cliente_telefone
                FROM contas c
                INNER JOIN clientes cl ON cl.id = c.cliente_id
                WHERE c.id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapearConta(reader);
            }
            return null;
        }

        public ContaCorrente ObterPorNumero(string numeroConta)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT c.id, c.numero_conta, c.agencia, c.saldo, c.tipo_conta, c.cliente_id,
                       cl.nome AS cliente_nome, cl.cpf AS cliente_cpf, cl.email AS cliente_email, cl.telefone AS cliente_telefone
                FROM contas c
                INNER JOIN clientes cl ON cl.id = c.cliente_id
                WHERE c.numero_conta = @numero_conta;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@numero_conta", numeroConta);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapearConta(reader);
            }
            return null;
        }

        public List<ContaCorrente> ListarTodas()
        {
            var lista = new List<ContaCorrente>();
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT c.id, c.numero_conta, c.agencia, c.saldo, c.tipo_conta, c.cliente_id,
                       cl.nome AS cliente_nome, cl.cpf AS cliente_cpf, cl.email AS cliente_email, cl.telefone AS cliente_telefone
                FROM contas c
                INNER JOIN clientes cl ON cl.id = c.cliente_id
                ORDER BY c.id;";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapearConta(reader));
            }
            return lista;
        }

        public List<ContaCorrente> ListarPorCliente(int clienteId)
        {
            var lista = new List<ContaCorrente>();
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT c.id, c.numero_conta, c.agencia, c.saldo, c.tipo_conta, c.cliente_id,
                       cl.nome AS cliente_nome, cl.cpf AS cliente_cpf, cl.email AS cliente_email, cl.telefone AS cliente_telefone
                FROM contas c
                INNER JOIN clientes cl ON cl.id = c.cliente_id
                WHERE c.cliente_id = @cliente_id
                ORDER BY c.id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cliente_id", clienteId);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(MapearConta(reader));
            }
            return lista;
        }

        private static ContaCorrente MapearConta(MySqlDataReader reader)
        {
            var cliente = new Cliente(
                reader.GetInt32("cliente_id"),
                reader.GetString("cliente_nome"),
                reader.GetString("cliente_cpf"),
                reader.GetString("cliente_email"),
                reader.GetString("cliente_telefone")
            );

            int id = reader.GetInt32("id");
            string numero = reader.GetString("numero_conta");
            string agencia = reader.GetString("agencia");
            decimal saldo = reader.GetDecimal("saldo");
            string tipo = reader.GetString("tipo_conta");

            if (string.Equals(tipo, "Universitaria", StringComparison.OrdinalIgnoreCase))
            {
                return new ContaCorrenteUniversitaria(id, numero, agencia, saldo, cliente.Id, cliente);
            }

            return new ContaCorrentePadrao(id, numero, agencia, saldo, cliente.Id, cliente);
        }
    }
}
