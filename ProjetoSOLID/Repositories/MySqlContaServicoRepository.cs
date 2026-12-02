using System;
using System.Collections.Generic;
using MySqlConnector;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Repositories
{
    /// <summary>
    /// SRP: Responsável exclusivamente pelo acesso a dados da tabela associativa N:N (conta_servicos) no MySQL.
    /// </summary>
    public class MySqlContaServicoRepository : IContaServicoRepository
    {
        private readonly MySqlConnectionFactory _connectionFactory;

        public MySqlContaServicoRepository(MySqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public void Vincular(ContaServico contaServico)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                INSERT INTO conta_servicos (conta_id, servico_id, data_adesao, taxa_contratada, ativo)
                VALUES (@conta_id, @servico_id, @data_adesao, @taxa_contratada, @ativo)
                ON DUPLICATE KEY UPDATE
                    data_adesao = VALUES(data_adesao),
                    taxa_contratada = VALUES(taxa_contratada),
                    ativo = 1;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@conta_id", contaServico.ContaId);
            cmd.Parameters.AddWithValue("@servico_id", contaServico.ServicoId);
            cmd.Parameters.AddWithValue("@data_adesao", contaServico.DataAdesao);
            cmd.Parameters.AddWithValue("@taxa_contratada", contaServico.TaxaContratada);
            cmd.Parameters.AddWithValue("@ativo", contaServico.Ativo ? 1 : 0);

            cmd.ExecuteNonQuery();
        }

        public void Desvincular(int contaId, int servicoId)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = "DELETE FROM conta_servicos WHERE conta_id = @conta_id AND servico_id = @servico_id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@conta_id", contaId);
            cmd.Parameters.AddWithValue("@servico_id", servicoId);
            cmd.ExecuteNonQuery();
        }

        public bool ExisteVinculoAtivo(int contaId, int servicoId)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT COUNT(1)
                FROM conta_servicos
                WHERE conta_id = @conta_id AND servico_id = @servico_id AND ativo = 1;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@conta_id", contaId);
            cmd.Parameters.AddWithValue("@servico_id", servicoId);

            long count = Convert.ToInt64(cmd.ExecuteScalar());
            return count > 0;
        }

        public List<ContaServico> ListarServicosPorConta(int contaId)
        {
            var lista = new List<ContaServico>();
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT cs.conta_id, cs.servico_id, cs.data_adesao, cs.taxa_contratada, cs.ativo,
                       s.nome AS servico_nome, s.descricao AS servico_descricao, s.taxa_mensal AS servico_taxa
                FROM conta_servicos cs
                INNER JOIN servicos s ON s.id = cs.servico_id
                WHERE cs.conta_id = @conta_id AND cs.ativo = 1
                ORDER BY s.nome;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@conta_id", contaId);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                var servico = new ServicoBancario(
                    reader.GetInt32("servico_id"),
                    reader.GetString("servico_nome"),
                    reader.GetString("servico_descricao"),
                    reader.GetDecimal("servico_taxa")
                );

                var vinculo = new ContaServico(
                    reader.GetInt32("conta_id"),
                    servico.Id,
                    reader.GetDecimal("taxa_contratada"),
                    reader.GetDateTime("data_adesao"),
                    reader.GetBoolean("ativo")
                )
                {
                    Servico = servico
                };

                lista.Add(vinculo);
            }
            return lista;
        }

        public List<ContaServico> ListarContasPorServico(int servicoId)
        {
            var lista = new List<ContaServico>();
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();

            const string sql = @"
                SELECT cs.conta_id, cs.servico_id, cs.data_adesao, cs.taxa_contratada, cs.ativo
                FROM conta_servicos cs
                WHERE cs.servico_id = @servico_id AND cs.ativo = 1;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@servico_id", servicoId);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new ContaServico(
                    reader.GetInt32("conta_id"),
                    reader.GetInt32("servico_id"),
                    reader.GetDecimal("taxa_contratada"),
                    reader.GetDateTime("data_adesao"),
                    reader.GetBoolean("ativo")
                ));
            }
            return lista;
        }
    }
}
