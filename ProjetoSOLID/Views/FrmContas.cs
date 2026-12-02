using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ProjetoSOLID.Controllers;
using ProjetoSOLID.Models;

namespace ProjetoSOLID.Views
{
    /// <summary>
    /// View Windows Forms para CRUD de Contas Correntes (Padrão e Universitária - LSP),
    /// vínculo com Cliente e operações financeiras de Depósito e Saque.
    /// </summary>
    public class FrmContas : Form
    {
        private readonly ContaController _contaController;
        private readonly ClienteController _clienteController;
        private readonly ServicoController _servicoController;

        private TextBox _txtId;
        private TextBox _txtNumeroConta;
        private TextBox _txtAgencia;
        private ComboBox _cmbTipoConta;
        private ComboBox _cmbCliente;
        private NumericUpDown _numSaldoInicial;
        private NumericUpDown _numValorOperacao;
        private DataGridView _dgvContas;
        private Label _lblSaldoDestaque;

        public FrmContas(
            ContaController contaController,
            ClienteController clienteController,
            ServicoController servicoController)
        {
            _contaController = contaController ?? throw new ArgumentNullException(nameof(contaController));
            _clienteController = clienteController ?? throw new ArgumentNullException(nameof(clienteController));
            _servicoController = servicoController ?? throw new ArgumentNullException(nameof(servicoController));

            ConfigurarComponentes();
            CarregarClientesCombo();
            CarregarGrid();
        }

        private void ConfigurarComponentes()
        {
            Text = "Gestão de Contas Correntes e Movimentações (LSP) - Banco SOLID";
            Size = new Size(1020, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 251);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(960, 600);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(19, 41, 75)
            };

            var lblTitulo = new Label
            {
                Text = "Contas Correntes (Padrão & Universitária) e Operações de Caixa",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };
            pnlHeader.Controls.Add(lblTitulo);

            // Grupo de Cadastro / Edição da Conta
            var grpConta = new GroupBox
            {
                Text = "Dados da Conta Corrente",
                Location = new Point(20, 76),
                Size = new Size(620, 175),
                BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            };

            var lblId = CriarLabel("ID:", 18, 28);
            _txtId = new TextBox
            {
                Location = new Point(18, 50),
                Width = 60,
                ReadOnly = true,
                BackColor = Color.FromArgb(235, 238, 245)
            };

            var lblNumero = CriarLabel("Nº da Conta:", 92, 28);
            _txtNumeroConta = new TextBox
            {
                Location = new Point(92, 50),
                Width = 125
            };

            var lblAgencia = CriarLabel("Agência:", 230, 28);
            _txtAgencia = new TextBox
            {
                Location = new Point(230, 50),
                Width = 85,
                Text = "0001"
            };

            var lblTipo = CriarLabel("Modalidade (LSP):", 330, 28);
            _cmbTipoConta = new ComboBox
            {
                Location = new Point(330, 50),
                Width = 145,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbTipoConta.Items.AddRange(new object[] { "Padrao", "Universitaria" });
            _cmbTipoConta.SelectedIndex = 0;

            var lblSaldoIni = CriarLabel("Saldo Inicial (R$):", 490, 28);
            _numSaldoInicial = new NumericUpDown
            {
                Location = new Point(490, 50),
                Width = 112,
                DecimalPlaces = 2,
                Maximum = 100000000,
                Minimum = 0
            };

            var lblCliente = CriarLabel("Titular (Cliente):", 18, 92);
            _cmbCliente = new ComboBox
            {
                Location = new Point(18, 114),
                Width = 285,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var btnCriar = CriarBotao("Abrir Conta", 315, 112, 95, Color.FromArgb(22, 163, 74));
            btnCriar.Click += (_, _) => CriarConta();

            var btnAtualizar = CriarBotao("Atualizar", 416, 112, 82, Color.FromArgb(37, 99, 235));
            btnAtualizar.Click += (_, _) => AtualizarConta();

            var btnExcluir = CriarBotao("Excluir", 504, 112, 55, Color.FromArgb(220, 38, 38));
            btnExcluir.Click += (_, _) => ExcluirConta();

            var btnLimpar = CriarBotao("Novo", 564, 112, 46, Color.FromArgb(100, 116, 139));
            btnLimpar.Click += (_, _) => LimparCampos();

            grpConta.Controls.AddRange(new Control[]
            {
                lblId, _txtId, lblNumero, _txtNumeroConta, lblAgencia, _txtAgencia,
                lblTipo, _cmbTipoConta, lblSaldoIni, _numSaldoInicial,
                lblCliente, _cmbCliente, btnCriar, btnAtualizar, btnExcluir, btnLimpar
            });

            // Grupo de Operações Financeiras (Depósito e Saque)
            var grpOperacoes = new GroupBox
            {
                Text = "Operações Financeiras na Conta Selecionada",
                Location = new Point(655, 76),
                Size = new Size(330, 175),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            };

            _lblSaldoDestaque = new Label
            {
                Text = "Saldo Atual: R$ 0,00",
                Location = new Point(18, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 118, 110)
            };

            var lblValorOp = CriarLabel("Valor da Operação (R$):", 18, 66);
            _numValorOperacao = new NumericUpDown
            {
                Location = new Point(18, 88),
                Width = 145,
                DecimalPlaces = 2,
                Maximum = 10000000,
                Minimum = 0.01m,
                Value = 100.00m
            };

            var btnDepositar = CriarBotao("Depositar (+)", 18, 126, 140, Color.FromArgb(13, 148, 136));
            btnDepositar.Click += (_, _) => RealizarDeposito();

            var btnSacar = CriarBotao("Sacar (-)", 170, 126, 140, Color.FromArgb(217, 119, 6));
            btnSacar.Click += (_, _) => RealizarSaque();

            var btnServicos = CriarBotao("Serviços N:N", 170, 86, 140, Color.FromArgb(79, 70, 229));
            btnServicos.Click += (_, _) => AbrirServicosDaContaSelecionada();

            grpOperacoes.Controls.AddRange(new Control[]
            {
                _lblSaldoDestaque, lblValorOp, _numValorOperacao, btnDepositar, btnSacar, btnServicos
            });

            _dgvContas = new DataGridView
            {
                Location = new Point(20, 266),
                Size = new Size(965, 325),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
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
            _dgvContas.SelectionChanged += (_, _) => PreencherCamposDaLinhaSelecionada();

            Controls.Add(pnlHeader);
            Controls.Add(grpConta);
            Controls.Add(grpOperacoes);
            Controls.Add(_dgvContas);
        }

        private void CarregarClientesCombo()
        {
            try
            {
                var clientes = _clienteController.ListarTodos();
                _cmbCliente.DataSource = clientes;
                _cmbCliente.DisplayMember = "Nome";
                _cmbCliente.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar clientes: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarGrid()
        {
            try
            {
                var contas = _contaController.ListarTodas()
                    .Select(c => new
                    {
                        c.Id,
                        Numero = c.NumeroConta,
                        c.Agencia,
                        Modalidade = c.TipoConta,
                        Titular = c.Cliente?.Nome ?? $"Cliente #{c.ClienteId}",
                        CPF = c.Cliente?.Cpf ?? "-",
                        ClienteId = c.ClienteId,
                        Saldo = c.Saldo.ToString("C2"),
                        TaxaManutencaoBase = c.TaxaManutencaoBase.ToString("C2"),
                        DescontoServicos = $"{c.PercentualDescontoServicos * 100:0}%",
                        TarifaTotalMensal = _contaController.CalcularTarifaTotal(c.Id).ToString("C2")
                    })
                    .ToList();

                _dgvContas.DataSource = contas;
                if (_dgvContas.Columns["ClienteId"] != null)
                {
                    _dgvContas.Columns["ClienteId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CriarConta()
        {
            if (_cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Cadastre e selecione um cliente titular.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int clienteId = Convert.ToInt32(_cmbCliente.SelectedValue);
                string tipo = _cmbTipoConta.SelectedItem?.ToString() ?? "Padrao";

                _contaController.CriarConta(
                    _txtNumeroConta.Text,
                    _txtAgencia.Text,
                    _numSaldoInicial.Value,
                    clienteId,
                    tipo);

                MessageBox.Show("Conta corrente aberta com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validação de Negócio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AtualizarConta()
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Selecione uma conta na tabela para atualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int clienteId = Convert.ToInt32(_cmbCliente.SelectedValue);
                string tipo = _cmbTipoConta.SelectedItem?.ToString() ?? "Padrao";

                _contaController.AtualizarConta(id, _txtNumeroConta.Text, _txtAgencia.Text, clienteId, tipo);
                MessageBox.Show("Conta corrente atualizada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validação de Negócio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExcluirConta()
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Selecione uma conta na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Confirma a exclusão da conta nº {_txtNumeroConta.Text}?",
                "Confirmar Exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _contaController.RemoverConta(id);
                MessageBox.Show("Conta excluída com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao Excluir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RealizarDeposito()
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Selecione uma conta na tabela para realizar o depósito.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var conta = _contaController.Depositar(id, _numValorOperacao.Value);
                MessageBox.Show(
                    $"Depósito de {_numValorOperacao.Value:C2} realizado!\nNovo saldo: {conta.Saldo:C2}",
                    "Depósito Confirmado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                CarregarGrid();
                SelecionarContaNoGrid(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Operação Não Realizada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RealizarSaque()
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Selecione uma conta na tabela para realizar o saque.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var conta = _contaController.Sacar(id, _numValorOperacao.Value);
                MessageBox.Show(
                    $"Saque de {_numValorOperacao.Value:C2} realizado!\nNovo saldo: {conta.Saldo:C2}",
                    "Saque Confirmado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                CarregarGrid();
                SelecionarContaNoGrid(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Saldo Insuficiente / Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AbrirServicosDaContaSelecionada()
        {
            int? contaId = int.TryParse(_txtId.Text, out int id) ? id : null;
            using var frm = new FrmServicosConta(_contaController, _servicoController, contaId);
            frm.ShowDialog(this);
            CarregarGrid();
            if (contaId.HasValue)
                SelecionarContaNoGrid(contaId.Value);
        }

        private void PreencherCamposDaLinhaSelecionada()
        {
            if (_dgvContas.CurrentRow == null)
                return;

            _txtId.Text = _dgvContas.CurrentRow.Cells["Id"].Value?.ToString();
            _txtNumeroConta.Text = _dgvContas.CurrentRow.Cells["Numero"].Value?.ToString();
            _txtAgencia.Text = _dgvContas.CurrentRow.Cells["Agencia"].Value?.ToString();

            string modalidade = _dgvContas.CurrentRow.Cells["Modalidade"].Value?.ToString();
            if (!string.IsNullOrEmpty(modalidade) && _cmbTipoConta.Items.Contains(modalidade))
                _cmbTipoConta.SelectedItem = modalidade;

            if (int.TryParse(_dgvContas.CurrentRow.Cells["ClienteId"].Value?.ToString(), out int clienteId))
                _cmbCliente.SelectedValue = clienteId;

            if (int.TryParse(_txtId.Text, out int contaId))
            {
                var conta = _contaController.ObterPorId(contaId);
                if (conta != null)
                {
                    _numSaldoInicial.Value = Math.Clamp(conta.Saldo, _numSaldoInicial.Minimum, _numSaldoInicial.Maximum);
                    _lblSaldoDestaque.Text = $"Saldo Atual: {conta.Saldo:C2}";
                }
            }
        }

        private void SelecionarContaNoGrid(int contaId)
        {
            foreach (DataGridViewRow row in _dgvContas.Rows)
            {
                if (int.TryParse(row.Cells["Id"].Value?.ToString(), out int rowId) && rowId == contaId)
                {
                    row.Selected = true;
                    _dgvContas.CurrentCell = row.Cells[0];
                    PreencherCamposDaLinhaSelecionada();
                    break;
                }
            }
        }

        private void LimparCampos()
        {
            _txtId.Clear();
            _txtNumeroConta.Clear();
            _txtAgencia.Text = "0001";
            _cmbTipoConta.SelectedIndex = 0;
            _numSaldoInicial.Value = 0;
            _lblSaldoDestaque.Text = "Saldo Atual: R$ 0,00";
            _dgvContas.ClearSelection();
            _txtNumeroConta.Focus();
        }

        private static Label CriarLabel(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105)
            };
        }

        private static Button CriarBotao(string texto, int x, int y, int largura, Color corFundo)
        {
            var btn = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(largura, 32),
                BackColor = corFundo,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
