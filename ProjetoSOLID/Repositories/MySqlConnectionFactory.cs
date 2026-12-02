using System;
using MySqlConnector;

namespace ProjetoSOLID.Repositories
{
    /// <summary>
    /// SRP: Responsável exclusivamente por prover e testar conexões com o banco MySQL (db_banco_solid).
    /// </summary>
    public class MySqlConnectionFactory
    {
        public string ConnectionString { get; }

        public MySqlConnectionFactory(string connectionString = null)
        {
            ConnectionString = string.IsNullOrWhiteSpace(connectionString)
                ? Environment.GetEnvironmentVariable("BANCO_SOLID_CONN")
                  ?? "Server=localhost;Port=3306;Database=db_banco_solid;Uid=root;Pwd=;"
                : connectionString;
        }

        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public bool TestarConexao(out string mensagemErro)
        {
            try
            {
                using var conn = CreateConnection();
                conn.Open();
                mensagemErro = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                mensagemErro = ex.Message;
                return false;
            }
        }
    }
}
