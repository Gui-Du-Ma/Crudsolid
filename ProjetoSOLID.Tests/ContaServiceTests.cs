using System;
using System.Collections.Generic;
using ProjetoSOLID.Models;
using ProjetoSOLID.Repositories;
using ProjetoSOLID.Services;
using Xunit;

namespace ProjetoSOLID.Tests
{
    public class ContaServiceTests
    {
        private static (ContaService service, InMemoryDatabaseContext ctx) CriarAmbienteDeTeste()
        {
            var ctx = new InMemoryDatabaseContext();
            var clienteRepo = new InMemoryClienteRepository(ctx);
            var contaRepo = new InMemoryContaRepository(ctx);
            var servicoRepo = new InMemoryServicoRepository(ctx);
            var contaServicoRepo = new InMemoryContaServicoRepository(ctx);
            var tarifaCalc = new TarifaPadraoCalculator();

            var service = new ContaService(clienteRepo, contaRepo, servicoRepo, contaServicoRepo, tarifaCalc);
            return (service, ctx);
        }

        [Fact]
        public void Depositar_ValorValido_DeveAumentarSaldoDaConta()
        {
            // Arrange
            var (service, _) = CriarAmbienteDeTeste();
            var cliente = service.CadastrarCliente("João Silva", "111.222.333-44", "joao@email.com", "11999990000");
            var conta = service.CriarConta("1001-0", "0001", 500.00m, cliente.Id, "Padrao");

            // Act
            var contaAtualizada = service.Depositar(conta.Id, 250.50m);

            // Assert
            Assert.Equal(750.50m, contaAtualizada.Saldo);
        }

        [Fact]
        public void Sacar_ValorMenorOuIgualAoSaldo_DeveSubtrairDoSaldo()
        {
            // Arrange
            var (service, _) = CriarAmbienteDeTeste();
            var cliente = service.CadastrarCliente("Maria Souza", "222.333.444-55", "maria@email.com", "11988887777");
            var conta = service.CriarConta("2002-0", "0001", 1000.00m, cliente.Id, "Padrao");

            // Act
            var contaAtualizada = service.Sacar(conta.Id, 400.00m);

            // Assert
            Assert.Equal(600.00m, contaAtualizada.Saldo);
        }

        [Fact]
        public void Sacar_ValorMaiorQueSaldo_DeveLancarInvalidOperationException()
        {
            // Arrange
            var (service, _) = CriarAmbienteDeTeste();
            var cliente = service.CadastrarCliente("Pedro Santos", "333.444.555-66", "pedro@email.com", "11977776666");
            var conta = service.CriarConta("3003-0", "0001", 300.00m, cliente.Id, "Universitaria");

            // Act & Assert
            var ex = Assert.Throws<InvalidOperationException>(() => service.Sacar(conta.Id, 300.01m));
            Assert.Contains("Saldo insuficiente", ex.Message);
        }

        [Fact]
        public void LiskovSubstitutionPrinciple_SubclassesDeContaCorrente_DevemRespeitarContratoBase()
        {
            // Arrange: Polimorfismo via classe base ContaCorrente (LSP)
            var contas = new List<ContaCorrente>
            {
                new ContaCorrentePadrao(1, "10-1", "0001", 200m, 1),
                new ContaCorrenteUniversitaria(2, "20-2", "0001", 200m, 1)
            };

            // Act & Assert: Ambas podem ser substituídas pela classe base sem quebrar pré ou pós-condições
            foreach (var conta in contas)
            {
                conta.Depositar(100m);
                Assert.Equal(300m, conta.Saldo);

                conta.Sacar(50m);
                Assert.Equal(250m, conta.Saldo);

                Assert.Throws<InvalidOperationException>(() => conta.Sacar(500m));
            }
        }

        [Fact]
        public void OpenClosedPrinciple_CalculoDeTarifaPadraoEVip_DevePermitirExtensaoSemModificarContaService()
        {
            // Arrange
            var (service, ctx) = CriarAmbienteDeTeste();
            var cliente = service.CadastrarCliente("Lucas Lima", "444.555.666-77", "lucas@email.com", "11966665555");

            var contaPadrao = service.CriarConta("4001-1", "0001", 12000m, cliente.Id, "Padrao");
            var contaUniv = service.CriarConta("4002-2", "0001", 800m, cliente.Id, "Universitaria");

            var servicoCartao = new ServicoBancario(1, "Cartão Platinum", "Cartão VIP", 50.00m);
            var servicoSeguro = new ServicoBancario(2, "Seguro Residencial", "Assistência 24h", 30.00m);
            ctx.Servicos.AddRange(new[] { servicoCartao, servicoSeguro });

            service.VincularServico(contaPadrao.Id, servicoCartao.Id);
            service.VincularServico(contaPadrao.Id, servicoSeguro.Id);

            service.VincularServico(contaUniv.Id, servicoCartao.Id);
            service.VincularServico(contaUniv.Id, servicoSeguro.Id);

            // Act 1: Regra Padrão
            // Conta Padrão: Manutenção R$ 15,00 + (50 + 30) sem desconto = R$ 95,00
            decimal tarifaContaPadrao = service.CalcularTarifaTotalConta(contaPadrao.Id);
            // Conta Universitária: Manutenção R$ 0,00 + (50 + 30) com 50% de desconto = R$ 40,00
            decimal tarifaContaUniv = service.CalcularTarifaTotalConta(contaUniv.Id);

            // Assert 1
            Assert.Equal(95.00m, tarifaContaPadrao);
            Assert.Equal(40.00m, tarifaContaUniv);

            // Act 2: Alterna para nova regra OCP (TarifaVipPorSaldoCalculator - isenta saldo >= 10.000)
            service.AlterarCalculadoraTarifa(new TarifaVipPorSaldoCalculator(10000m));
            decimal tarifaContaPadraoVip = service.CalcularTarifaTotalConta(contaPadrao.Id);
            decimal tarifaContaUnivSemVip = service.CalcularTarifaTotalConta(contaUniv.Id);

            // Assert 2
            Assert.Equal(0.00m, tarifaContaPadraoVip);
            Assert.Equal(40.00m, tarifaContaUnivSemVip);
        }

        [Fact]
        public void RelacionamentoNN_VincularEDesvincularServicos_DeveFuncionarEImpedirDuplicidade()
        {
            // Arrange
            var (service, ctx) = CriarAmbienteDeTeste();
            var cliente = service.CadastrarCliente("Fernanda Costa", "555.666.777-88", "fernanda@email.com", "11955554444");
            var contaA = service.CriarConta("5001-1", "0001", 1500m, cliente.Id, "Padrao");
            var contaB = service.CriarConta("5002-2", "0001", 2500m, cliente.Id, "Universitaria");

            var s1 = new ServicoBancario(1, "Pix Ilimitado", "Pix Segurado", 15.00m);
            var s2 = new ServicoBancario(2, "Investimento Automático", "CDI 102%", 10.00m);
            ctx.Servicos.AddRange(new[] { s1, s2 });

            // Act: Uma conta com múltiplos serviços e um mesmo serviço em múltiplas contas (N:N)
            service.VincularServico(contaA.Id, s1.Id);
            service.VincularServico(contaA.Id, s2.Id);
            service.VincularServico(contaB.Id, s1.Id);

            // Assert
            Assert.Equal(2, service.ListarServicosContratados(contaA.Id).Count);
            Assert.Single(service.ListarServicosContratados(contaB.Id));
            Assert.Empty(service.ListarServicosDisponiveisParaConta(contaA.Id));

            // Impedir vincular o mesmo serviço duas vezes na mesma conta
            Assert.Throws<InvalidOperationException>(() => service.VincularServico(contaA.Id, s1.Id));

            // Desvincular serviço e validar retorno para disponíveis
            service.DesvincularServico(contaA.Id, s1.Id);
            Assert.Single(service.ListarServicosContratados(contaA.Id));
            Assert.Single(service.ListarServicosDisponiveisParaConta(contaA.Id));
        }

        [Fact]
        public void CadastrarClienteOuContaDuplicada_DeveImpedirDuplicidadeDeCpfENumeroConta()
        {
            // Arrange
            var (service, _) = CriarAmbienteDeTeste();
            var cliente = service.CadastrarCliente("Rafael Rocha", "999.888.777-66", "rafael@email.com", "11944443333");
            service.CriarConta("9000-1", "0001", 100m, cliente.Id, "Padrao");

            // Act & Assert: CPF duplicado
            Assert.Throws<InvalidOperationException>(() =>
                service.CadastrarCliente("Outro Nome", "999.888.777-66", "outro@email.com", "11900001111"));

            // Act & Assert: Número de conta duplicado
            Assert.Throws<InvalidOperationException>(() =>
                service.CriarConta("9000-1", "0002", 500m, cliente.Id, "Universitaria"));
        }
    }
}
