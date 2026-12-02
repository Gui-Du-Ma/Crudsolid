using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ProjetoSOLID.Controllers;
using ProjetoSOLID.Models;
using ProjetoSOLID.Services;

namespace ProjetoSOLID.Views
{
    /// <summary>
    /// View dedicada ao relacionamento Muitos-para-Muitos (N:N) entre Conta Corrente e Serviços Bancários.
    /// Permite selecionar uma Conta Corrente, visualizar o catálogo disponível vs. serviços contratados pela conta,
    /// vincular e desvincular pacotes e calcular o valor total de tarifas mensais via ITarifaCalculator (OCP).
    /// </summary>
    public class FrmServicosConta : Form
    {
        private readonly ContaController _contaController;
        private readonly ServicoController _servicoController;
        private readonly int? _contaInicialId;

        private ComboBox _cmbContas;
        private ComboBox _cmbRegraTarifaOcp;
        private Label _lblInfoConta;
        private Label _lblResumoTarifas;
        private DataGridView _dgvDisponiveis;
        private DataGridView _dgvContratados;

        private TextBox _txtNovoServicoNome;
        private TextBox _txtNovoServicoDescricao;
        private NumericUpDown _numNovoServicoTaxa;

        public FrmServicosConta(
            ContaController contaController,
            ServicoController servicoController,
            int? contaInicialId = null)
        {
            _contaController = contaController ?? throw new ArgumentNullException(nameof(contaController));
            _servicoController = servicoController ?? throw new ArgumentNullException(nameof(servicoController));
            _contaInicialId = contaInicialId;

            ConfigurarComponentes();
            CarregarContas();
        }

        private void ConfigurarComponentes()
        {
            Text = "Gestão de Serviços e Pacotes por Conta (Relacionamento N:N & OCP) - Banco SOLID";
            Size = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 251);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(1020, 650);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(19, 41, 75)
            };

            var lblTitulo = new Label
            {
                Text = "Catálogo de Serviços Bancários e Vínculos Muitos-para-Muitos (N:N)",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };
            pnlHeader.Controls.Add(lblTitulo);

            // Painel de seleção da Conta e Regra OCP
            var grpSelecao = new GroupBox
            {
                Text = "1. Selecionar Conta Corrente e Política de Tarifação (OCP)",
                Location = new Point(20, 74),
                Size = new Size(1045, 102),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            };

            var lblConta = new Label
            {
                Text = "Conta Corrente:",
                Location = new Point(18, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };

            _cmbContas = new ComboBox
            {
                Location = new Point(18, 50),
                Width = 420,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };
            _cmbContas.SelectedIndexChanged += (_, _) => AtualizarListasServicos();

            var lblOcp = new Label
            {
                Text = "Calculadora de Tarifa (OCP - ITarifaCalculator):",
                Location = new Point(455, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };

            _cmbRegraTarifaOcp = new ComboBox
            {
                Location = new Point(455, 50),
                Width = 285,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };
            _cmbRegraTarifaOcp.Items.AddRange(new object[]
            {
                "TarifaPadraoCalculator (Padrão por Modalidade)",
                "TarifaVipPorSaldoCalculator (Isento se Saldo >= R$ 10.000)"
            });
            _cmbRegraTarifaOcp.SelectedIndex = _servicoController.ObterNomeRegraTarifa().Contains("VIP", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            _cmbRegraTarifaOcp.SelectedIndexChanged += (_, _) => AlterarCalculadoraOcp();

            _lblInfoConta = new Label
            {
                Text = "Selecione uma conta...",
                Location = new Point(755, 30),
                Size = new Size(275, 60),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            grpSelecao.Controls.AddRange(new Control[]
            {
                lblConta, _cmbContas, lblOcp, _cmbRegraTarifaOcp, _lblInfoConta
            });

            // Coluna Esquerda: Serviços Disponíveis no Catálogo
            var grpDisponiveis = new GroupBox
            {
                Text = "2. Serviços Disponíveis para Contratação",
                Location = new Point(20, 186),
                Size = new Size(455, 315),
                BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            };

            _dgvDisponiveis = CriarGrid();
            _dgvDisponiveis.Location = new Point(14, 28);
            _dgvDisponiveis.Size = new Size(427, 272);
            grpDisponiveis.Controls.Add(_dgvDisponiveis);

            // Botões Centrais Vincular / Desvincular
            var btnVincular = new Button
            {
                Text = "Vincular >>",
                Location = new Point(488, 290),
                Size = new Size(110, 42),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnVincular.FlatAppearance.BorderSize = 0;
            btnVincular.Click += (_, _) => VincularServicoSelecionado();

            var btnDesvincular = new Button
            {
                Text = "<< Desvincular",
                Location = new Point(488, 345),
                Size = new Size(110, 42),
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDesvincular.FlatAppearance.BorderSize = 0;
            btnDesvincular.Click += (_, _) => DesvincularServicoSelecionado();

            // Coluna Direita: Serviços Contratados pela Conta (N:N)
            var grpContratados = new GroupBox
            {
                Text = "3. Serviços Contratados pela Conta (Tabela Associativa conta_servicos)",
                Location = new Point(610, 186),
                Size = new Size(455, 315),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            };

            _dgvContratados = CriarGrid();
            _dgvContratados.Location = new Point(14, 28);
            _dgvContratados.Size = new Size(427, 272);
            _dgvContratados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpContratados.Controls.Add(_dgvContratados);

            // Painel de Resumo Financeiro de Taxas Mensais
            var pnlResumo = new Panel
            {
                Location = new Point(20, 510),
                Size = new Size(1045, 52),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(238, 242, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            _lblResumoTarifas = new Label
            {
                Text = "Total de Taxas Mensais da Conta: R$ 0,00",
                Location = new Point(16, 15),
                Size = new Size(1015, 24),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138)
            };
            pnlResumo.Controls.Add(_lblResumoTarifas);

            // Grupo Inferior: Adicionar Novo Serviço ao Catálogo Bancário
            var grpCatalogo = new GroupBox
            {
                Text = "Expandir Catálogo de Serviços Bancários (Disponível para Múltiplas Contas)",
                Location = new Point(20, 570),
                Size = new Size(1045, 78),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold)
            };

            var lblNomeSrv = new Label { Text = "Nome:", Location = new Point(15, 34), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            _txtNovoServicoNome = new TextBox { Location = new Point(62, 31), Width = 200, Font = new Font("Segoe UI", 9F) };

            var lblDescSrv = new Label { Text = "Descrição:", Location = new Point(275, 34), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            _txtNovoServicoDescricao = new TextBox { Location = new Point(345, 31), Width = 365, Font = new Font("Segoe UI", 9F) };

            var lblTaxaSrv = new Label { Text = "Taxa Mensal (R$):", Location = new Point(722, 34), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            _numNovoServicoTaxa = new NumericUpDown
            {
                Location = new Point(830, 31),
                Width = 85,
                DecimalPlaces = 2,
                Maximum = 5000,
                Value = 19.90m,
                Font = new Font("Segoe UI", 9F)
            };

            var btnAddCatalogo = new Button
            {
                Text = "+ Catálogo",
                Location = new Point(925, 29),
                Size = new Size(105, 30),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAddCatalogo.FlatAppearance.BorderSize = 0;
            btnAddCatalogo.Click += (_, _) => AdicionarNovoServicoAoCatalogo();

            grpCatalogo.Controls.AddRange(new Control[]
            {
                lblNomeSrv, _txtNovoServicoNome, lblDescSrv, _txtNovoServicoDescricao,
                lblTaxaSrv, _numNovoServicoTaxa, btnAddCatalogo
            });

            Controls.Add(pnlHeader);
            Controls.Add(grpSelecao);
            Controls.Add(grpDisponiveis);
            Controls.Add(btnVincular);
            Controls.Add(btnDesvincular);
            Controls.Add(grpContratados);
            Controls.Add(pnlResumo);
            Controls.Add(grpCatalogo);
        }

        private static DataGridView CriarGrid()
        {
            return new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
        }

        private void CarregarContas()
        {
            var contas = _contaController.ListarTodas();
            _cmbContas.DataSource = contas;
            _cmbContas.DisplayMember = "ResumoConta";
            _cmbContas.ValueMember = "Id";

            if (_contaInicialId.HasValue)
            {
                _cmbContas.SelectedValue = _contaInicialId.Value;
            }

            AtualizarListasServicos();
        }

        private void AlterarCalculadoraOcp()
        {
            if (_cmbRegraTarifaOcp.SelectedIndex == 1)
            {
                _servicoController.AlterarCalculadoraTarifa(new TarifaVipPorSaldoCalculator(10000m));
            }
            else
            {
                _servicoController.AlterarCalculadoraTarifa(new TarifaPadraoCalculator());
            }

            AtualizarListasServicos();
        }

        private void AtualizarListasServicos()
        {
            if (_cmbContas.SelectedItem is not ContaCorrente contaSelecionada)
                return;

            var conta = _contaController.ObterPorId(contaSelecionada.Id) ?? contaSelecionada;

            _lblInfoConta.Text =
                $"Titular: {conta.Cliente?.Nome}\n" +
                $"Modalidade: {conta.TipoConta} | Saldo: {conta.Saldo:C2}\n" +
                $"Manutenção Base: {conta.TaxaManutencaoBase:C2} | Desconto Pacotes: {conta.PercentualDescontoServicos * 100:0}%";

            var disponiveis = _servicoController.ListarDisponiveisParaConta(conta.Id)
                .Select(s => new
                {
                    s.Id,
                    Servico = s.Nome,
                    TaxaMensal = s.TaxaMensal.ToString("C2"),
                    ContasVinculadas = _servicoController.ListarContasPorServico(s.Id).Count,
                    s.Descricao
                })
                .ToList();

            var contratados = _servicoController.ListarContratadosPorConta(conta.Id);
            var contratadosView = contratados
                .Select(cs => new
                {
                    ServicoId = cs.ServicoId,
                    Servico = cs.Servico?.Nome ?? $"Serviço #{cs.ServicoId}",
                    TaxaMensal = cs.TaxaContratada.ToString("C2"),
                    Adesao = cs.DataAdesao.ToString("dd/MM/yyyy HH:mm")
                })
                .ToList();

            _dgvDisponiveis.DataSource = disponiveis;
            _dgvContratados.DataSource = contratadosView;

            decimal somaBrutaServicos = contratados.Sum(c => c.TaxaContratada);
            decimal totalFinalOcp = _servicoController.CalcularTarifaTotalConta(conta.Id);

            _lblResumoTarifas.Text =
                $"Serviços Contratados ({contratados.Count}): {somaBrutaServicos:C2}  |  " +
                $"Manutenção Base ({conta.TipoConta}): {conta.TaxaManutencaoBase:C2}  |  " +
                $"Total Mensal Calculado [{_servicoController.ObterNomeRegraTarifa()}]: {totalFinalOcp:C2}";
        }

        private void VincularServicoSelecionado()
        {
            if (_cmbContas.SelectedItem is not ContaCorrente conta)
            {
                MessageBox.Show("Selecione uma conta corrente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_dgvDisponiveis.CurrentRow == null)
            {
                MessageBox.Show("Selecione um serviço disponível na lista da esquerda para vincular.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int servicoId = Convert.ToInt32(_dgvDisponiveis.CurrentRow.Cells["Id"].Value);
                _servicoController.VincularServico(conta.Id, servicoId);
                AtualizarListasServicos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Regra de Negócio N:N", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DesvincularServicoSelecionado()
        {
            if (_cmbContas.SelectedItem is not ContaCorrente conta)
                return;

            if (_dgvContratados.CurrentRow == null)
            {
                MessageBox.Show("Selecione um serviço contratado na lista da direita para desvincular.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int servicoId = Convert.ToInt32(_dgvContratados.CurrentRow.Cells["ServicoId"].Value);
                _servicoController.DesvincularServico(conta.Id, servicoId);
                AtualizarListasServicos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao Desvincular", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AdicionarNovoServicoAoCatalogo()
        {
            try
            {
                _servicoController.CadastrarNovoServicoCatalogo(
                    _txtNovoServicoNome.Text,
                    _txtNovoServicoDescricao.Text,
                    _numNovoServicoTaxa.Value);

                _txtNovoServicoNome.Clear();
                _txtNovoServicoDescricao.Clear();
                _numNovoServicoTaxa.Value = 19.90m;

                MessageBox.Show("Novo serviço adicionado ao catálogo bancário!", "Catálogo Atualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarListasServicos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
