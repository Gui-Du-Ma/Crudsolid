using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ProjetoSOLID.Controllers;

namespace ProjetoSOLID.Views
{
    /// <summary>
    /// Tela principal (Menu) do Sistema Bancário SOLID em Windows Forms.
    /// Apresenta indicadores em tempo real e acesso aos módulos de Clientes, Contas Correntes e Serviços N:N.
    /// </summary>
    public class FrmPrincipal : Form
    {
        private readonly ClienteController _clienteController;
        private readonly ContaController _contaController;
        private readonly ServicoController _servicoController;
        private readonly string _modoPersistencia;

        private Label _lblKpiClientes;
        private Label _lblKpiContas;
        private Label _lblKpiPatrimonio;
        private Label _lblKpiServicos;

        public FrmPrincipal(
            ClienteController clienteController,
            ContaController contaController,
            ServicoController servicoController,
            string modoPersistencia)
        {
            _clienteController = clienteController ?? throw new ArgumentNullException(nameof(clienteController));
            _contaController = contaController ?? throw new ArgumentNullException(nameof(contaController));
            _servicoController = servicoController ?? throw new ArgumentNullException(nameof(servicoController));
            _modoPersistencia = modoPersistencia ?? "MySQL";

            ConfigurarComponentes();
            AtualizarIndicadores();
        }

        private void ConfigurarComponentes()
        {
            Text = "Banco SOLID - Sistema de Gestão de Contas Correntes e Serviços Bancários (MVC + SOLID + N:N)";
            Size = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(920, 580);

            // Cabeçalho Principal
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 95,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            var lblTitulo = new Label
            {
                Text = "BANCO SOLID | Gestão de Contas Correntes & Pacotes de Serviços",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(28, 20)
            };

            var lblSubtitulo = new Label
            {
                Text = $"Arquitetura MVC  •  5 Princípios SOLID (SRP, OCP, LSP, ISP, DIP)  •  Relacionamento N:N  •  Persistência: {_modoPersistencia}",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(30, 56)
            };

            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(lblSubtitulo);

            // Cartões de Indicadores (KPIs)
            _lblKpiClientes = CriarCardIndicador("Clientes Ativos", "0", 28, 118, Color.FromArgb(37, 99, 235));
            _lblKpiContas = CriarCardIndicador("Contas Correntes", "0", 258, 118, Color.FromArgb(13, 148, 136));
            _lblKpiPatrimonio = CriarCardIndicador("Saldo Total Custodiado", "R$ 0,00", 488, 118, Color.FromArgb(22, 163, 74));
            _lblKpiServicos = CriarCardIndicador("Catálogo de Serviços", "0", 718, 118, Color.FromArgb(124, 58, 237));

            // Módulos Principais
            var grpModulos = new GroupBox
            {
                Text = "Módulos do Sistema Bancário",
                Location = new Point(28, 232),
                Size = new Size(905, 215),
                BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold)
            };

            var btnModClientes = CriarBotaoModulo(
                "1. Gestão de Clientes",
                "CRUD completo de clientes correntistas\nValidação de CPF único e integridade",
                25, 38, Color.FromArgb(30, 64, 175));
            btnModClientes.Click += (_, _) =>
            {
                using var frm = new FrmClientes(_clienteController);
                frm.ShowDialog(this);
                AtualizarIndicadores();
            };

            var btnModContas = CriarBotaoModulo(
                "2. Contas Correntes & Caixa",
                "Contas Padrão e Universitária (LSP)\nDepósitos, Saques com validação e vínculo 1:N",
                315, 38, Color.FromArgb(15, 118, 110));
            btnModContas.Click += (_, _) =>
            {
                using var frm = new FrmContas(_contaController, _clienteController, _servicoController);
                frm.ShowDialog(this);
                AtualizarIndicadores();
            };

            var btnModServicos = CriarBotaoModulo(
                "3. Serviços da Conta (N:N)",
                "Vincular/Desvincular múltiplos serviços\nCálculo de tarifa mensal polimórfico (OCP)",
                605, 38, Color.FromArgb(109, 40, 217));
            btnModServicos.Click += (_, _) =>
            {
                using var frm = new FrmServicosConta(_contaController, _servicoController);
                frm.ShowDialog(this);
                AtualizarIndicadores();
            };

            grpModulos.Controls.AddRange(new Control[] { btnModClientes, btnModContas, btnModServicos });

            // Resumo Arquitetural SOLID no Rodapé
            var grpSolid = new GroupBox
            {
                Text = "Resumo da Aplicação dos 5 Princípios SOLID na Solução",
                Location = new Point(28, 460),
                Size = new Size(905, 102),
                BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            };

            var lblSolidResumo = new Label
            {
                Text =
                    "• [S] SRP: Repositories cuidam apenas de persistência MySQL; ContaService isola regras de negócio; Views apenas exibem dados.\n" +
                    "• [O] OCP: ITarifaCalculator permite criar novas regras de cálculo (TarifaPadraoCalculator, TarifaVipPorSaldoCalculator) sem alterar ContaService.\n" +
                    "• [L] LSP: ContaCorrentePadrao e ContaCorrenteUniversitaria herdam de ContaCorrente preservando todos os contratos de saque/depósito.\n" +
                    "• [I] ISP & [D] DIP: Interfaces segregadas (IClienteRepository, IContaRepository, IServicoRepository, IContaServicoRepository) injetadas via construtor.",
                Location = new Point(16, 24),
                Size = new Size(870, 70),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
            grpSolid.Controls.Add(lblSolidResumo);

            Controls.Add(pnlHeader);
            Controls.Add( grpModulos);
            Controls.Add(grpSolid);
        }

        private Label CriarCardIndicador(string titulo, string valorInicial, int x, int y, Color corDestaque)
        {
            var pnlCard = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(215, 95),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var barraTopo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = corDestaque
            };

            var lblTit = new Label
            {
                Text = titulo,
                Location = new Point(14, 16),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            var lblVal = new Label
            {
                Text = valorInicial,
                Location = new Point(14, 44),
                AutoSize = true,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            pnlCard.Controls.Add(barraTopo);
            pnlCard.Controls.Add(lblTit);
            pnlCard.Controls.Add(lblVal);
            Controls.Add(pnlCard);

            return lblVal;
        }

        private static Button CriarBotaoModulo(string titulo, string descricao, int x, int y, Color corFundo)
        {
            var btn = new Button
            {
                Text = $"{titulo}\n\n{descricao}",
                Location = new Point(x, y),
                Size = new Size(275, 150),
                BackColor = corFundo,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void AtualizarIndicadores()
        {
            try
            {
                var clientes = _clienteController.ListarTodos();
                var contas = _contaController.ListarTodas();
                var servicos = _servicoController.ListarCatalogo();

                _lblKpiClientes.Text = clientes.Count.ToString();
                _lblKpiContas.Text = contas.Count.ToString();
                _lblKpiPatrimonio.Text = contas.Sum(c => c.Saldo).ToString("C2");
                _lblKpiServicos.Text = $"{servicos.Count} pacotes";
            }
            catch
            {
                // Ignora falhas visuais de atualização de KPI
            }
        }
    }
}
