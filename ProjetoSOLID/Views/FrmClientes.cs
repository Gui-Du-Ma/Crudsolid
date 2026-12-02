using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ProjetoSOLID.Controllers;

namespace ProjetoSOLID.Views
{
    /// <summary>
    /// View Windows Forms para CRUD completo de Clientes.
    /// Zero SQL no Form: toda interação ocorre exclusivamente via ClienteController.
    /// </summary>
    public class FrmClientes : Form
    {
        private readonly ClienteController _clienteController;

        private TextBox _txtId;
        private TextBox _txtNome;
        private TextBox _txtCpf;
        private TextBox _txtEmail;
        private TextBox _txtTelefone;
        private DataGridView _dgvClientes;
        private Label _lblTotal;

        public FrmClientes(ClienteController clienteController)
        {
            _clienteController = clienteController ?? throw new ArgumentNullException(nameof(clienteController));
            ConfigurarComponentes();
            CarregarGrid();
        }

        private void ConfigurarComponentes()
        {
            Text = "Gestão de Clientes - Banco SOLID";
            Size = new Size(920, 600);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 251);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            MinimumSize = new Size(860, 540);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(19, 41, 75),
                Padding = new Padding(20, 12, 20, 12)
            };

            var lblTitulo = new Label
            {
                Text = "Cadastro e Gestão de Clientes Correntistas",
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };
            pnlHeader.Controls.Add(lblTitulo);

            var grpForm = new GroupBox
            {
                Text = "Dados do Cliente",
                Location = new Point(20, 78),
                Size = new Size(860, 165),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                BackColor = Color.White
            };

            var lblId = CriarLabel("ID:", 20, 32);
            _txtId = new TextBox
            {
                Location = new Point(20, 54),
                Width = 70,
                ReadOnly = true,
                BackColor = Color.FromArgb(235, 238, 245),
                Font = new Font("Segoe UI", 9.5F)
            };

            var lblNome = CriarLabel("Nome Completo:", 110, 32);
            _txtNome = new TextBox
            {
                Location = new Point(110, 54),
                Width = 340,
                Font = new Font("Segoe UI", 9.5F)
            };

            var lblCpf = CriarLabel("CPF (ex.: 123.456.789-00):", 470, 32);
            _txtCpf = new TextBox
            {
                Location = new Point(470, 54),
                Width = 180,
                Font = new Font("Segoe UI", 9.5F)
            };

            var lblTelefone = CriarLabel("Telefone:", 670, 32);
            _txtTelefone = new TextBox
            {
                Location = new Point(670, 54),
                Width = 165,
                Font = new Font("Segoe UI", 9.5F)
            };

            var lblEmail = CriarLabel("E-mail:", 20, 92);
            _txtEmail = new TextBox
            {
                Location = new Point(20, 114),
                Width = 430,
                Font = new Font("Segoe UI", 9.5F)
            };

            var btnSalvar = CriarBotao("Cadastrar Novo", 470, 110, 125, Color.FromArgb(22, 163, 74));
            btnSalvar.Click += (_, _) => CadastrarCliente();

            var btnAtualizar = CriarBotao("Atualizar", 603, 110, 105, Color.FromArgb(37, 99, 235));
            btnAtualizar.Click += (_, _) => AtualizarCliente();

            var btnExcluir = CriarBotao("Excluir", 716, 110, 65, Color.FromArgb(220, 38, 38));
            btnExcluir.Click += (_, _) => ExcluirCliente();

            var btnLimpar = CriarBotao("Limpar", 788, 110, 62, Color.FromArgb(100, 116, 139));
            btnLimpar.Click += (_, _) => LimparCampos();

            grpForm.Controls.AddRange(new Control[]
            {
                lblId, _txtId, lblNome, _txtNome, lblCpf, _txtCpf,
                lblTelefone, _txtTelefone, lblEmail, _txtEmail,
                btnSalvar, btnAtualizar, btnExcluir, btnLimpar
            });

            _dgvClientes = new DataGridView
            {
                Location = new Point(20, 258),
                Size = new Size(860, 265),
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
            _dgvClientes.SelectionChanged += (_, _) => PreencherCamposDaLinhaSelecionada();

            _lblTotal = new Label
            {
                Location = new Point(20, 530),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            Controls.Add(pnlHeader);
            Controls.Add(grpForm);
            Controls.Add(_dgvClientes);
            Controls.Add(_lblTotal);
        }

        private void CarregarGrid()
        {
            try
            {
                var clientes = _clienteController.ListarTodos()
                    .Select(c => new
                    {
                        c.Id,
                        c.Nome,
                        CPF = c.Cpf,
                        c.Email,
                        c.Telefone
                    })
                    .ToList();

                _dgvClientes.DataSource = clientes;
                _lblTotal.Text = $"Total de clientes cadastrados: {clientes.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar clientes: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CadastrarCliente()
        {
            try
            {
                _clienteController.Cadastrar(_txtNome.Text, _txtCpf.Text, _txtEmail.Text, _txtTelefone.Text);
                MessageBox.Show("Cliente cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validação de Negócio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AtualizarCliente()
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Selecione um cliente na tabela para atualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _clienteController.Atualizar(id, _txtNome.Text, _txtCpf.Text, _txtEmail.Text, _txtTelefone.Text);
                MessageBox.Show("Dados do cliente atualizados com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validação de Negócio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExcluirCliente()
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Selecione um cliente na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Confirma a exclusão do cliente '{_txtNome.Text}'?",
                "Confirmar Exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _clienteController.Remover(id);
                MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Operação Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PreencherCamposDaLinhaSelecionada()
        {
            if (_dgvClientes.CurrentRow == null)
                return;

            _txtId.Text = _dgvClientes.CurrentRow.Cells["Id"].Value?.ToString();
            _txtNome.Text = _dgvClientes.CurrentRow.Cells["Nome"].Value?.ToString();
            _txtCpf.Text = _dgvClientes.CurrentRow.Cells["CPF"].Value?.ToString();
            _txtEmail.Text = _dgvClientes.CurrentRow.Cells["Email"].Value?.ToString();
            _txtTelefone.Text = _dgvClientes.CurrentRow.Cells["Telefone"].Value?.ToString();
        }

        private void LimparCampos()
        {
            _txtId.Clear();
            _txtNome.Clear();
            _txtCpf.Clear();
            _txtEmail.Clear();
            _txtTelefone.Clear();
            _dgvClientes.ClearSelection();
            _txtNome.Focus();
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
                Size = new Size(largura, 33),
                BackColor = corFundo,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
