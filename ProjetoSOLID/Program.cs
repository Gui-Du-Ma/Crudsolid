using System;
using System.Windows.Forms;
using ProjetoSOLID.Controllers;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Repositories;
using ProjetoSOLID.Services;
using ProjetoSOLID.Views;

namespace ProjetoSOLID
{
    internal static class Program
    {
        /// <summary>
        /// Composition Root da aplicação Windows Forms.
        /// DIP (Dependency Inversion Principle): Configura e injeta as implementações concretas
        /// nas interfaces exigidas pelos Services e Controllers.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IClienteRepository clienteRepo;
            IContaRepository contaRepo;
            IServicoRepository servicoRepo;
            IContaServicoRepository contaServicoRepo;
            string modoPersistencia;

            var connectionFactory = new MySqlConnectionFactory();
            if (connectionFactory.TestarConexao(out _))
            {
                clienteRepo = new MySqlClienteRepository(connectionFactory);
                contaRepo = new MySqlContaRepository(connectionFactory);
                servicoRepo = new MySqlServicoRepository(connectionFactory);
                contaServicoRepo = new MySqlContaServicoRepository(connectionFactory);
                modoPersistencia = "MySQL (db_banco_solid)";
            }
            else
            {
                // Graças ao DIP e ISP, podemos substituir transparentemente pela implementação em memória
                // caso o MySQL local não esteja iniciado no computador.
                var inMemoryCtx = InMemoryDatabaseContext.CreateWithSeedData();
                clienteRepo = new InMemoryClienteRepository(inMemoryCtx);
                contaRepo = new InMemoryContaRepository(inMemoryCtx);
                servicoRepo = new InMemoryServicoRepository(inMemoryCtx);
                contaServicoRepo = new InMemoryContaServicoRepository(inMemoryCtx);
                modoPersistencia = "In-Memory Fallback (MySQL offline)";
            }

            ITarifaCalculator tarifaCalculator = new TarifaPadraoCalculator();

            var contaService = new ContaService(
                clienteRepo,
                contaRepo,
                servicoRepo,
                contaServicoRepo,
                tarifaCalculator);

            var clienteController = new ClienteController(clienteRepo, contaService);
            var contaController = new ContaController(contaRepo, contaService);
            var servicoController = new ServicoController(servicoRepo, contaServicoRepo, contaService);

            Application.Run(new FrmPrincipal(
                clienteController,
                contaController,
                servicoController,
                modoPersistencia));
        }
    }
}
