# Banco SOLID — Sistema de Gestão de Contas Correntes e Serviços Bancários (C# Windows Forms + MySQL)

Sistema bancário desktop desenvolvido em **C# (.NET 8 Windows Forms)** aplicando rigorosamente a arquitetura **MVC**, os **5 princípios SOLID**, persistência em **MySQL** (`MySqlConnector`), **Testes Automatizados (`xUnit`)** e **Integração Contínua (`GitHub Actions`)** com publicação automática de artefato executável.

--- 

## 1. Domínio e Relacionamento Muitos-para-Muitos (N:N)

O sistema evolui o domínio de Contas Correntes para contemplar:
1. **Clientes Correntistas (`Cliente`)**: Cadastro completo com validação de CPF único e proteção contra exclusão de clientes com contas ativas.
2. **Contas Correntes (`ContaCorrente`, `ContaCorrentePadrao`, `ContaCorrenteUniversitaria`)**: Relacionamento `1:N` com Cliente, operações de **Depósito** e **Saque** com validação de saldo, manutenção mensal e política de descontos por modalidade.
3. **Catálogo de Serviços e Pacotes Bancários (`ServicoBancario`)**: Cartão Platinum, Seguro Residencial, Pix Ilimitado, Cheque Especial, Investimento Automático CDI, Tag Pedágio, além de permitir cadastrar novos serviços no catálogo.
4. **Relacionamento Muitos-para-Muitos (`ContaServico` / tabela `conta_servicos`)**:
   - Uma **Conta Corrente** pode contratar **múltiplos Serviços Bancários**;
   - Um mesmo **Serviço Bancário** pode ser vinculado a **múltiplas Contas Correntes**;
   - A entidade associativa `ContaServico` registra `ContaId`, `ServicoId`, `DataAdesao`, `TaxaContratada` e `Ativo`.

---

## 2. Arquitetura MVC do Projeto

```text
CRUD SOLID/
├── database.sql                              # Script completo MySQL (db_banco_solid + tabelas + seeds)
├── ProjetoSOLID.slnx                         # Solution com ProjetoSOLID e ProjetoSOLID.Tests
├── .github/workflows/dotnet-build.yml        # Pipeline CI/CD (Build + Test + Artifact WinForms)
├── ProjetoSOLID/
│   ├── Models/
│   │   ├── Cliente.cs
│   │   ├── ContaCorrente.cs                  # Classe base abstrata
│   │   ├── ContaCorrentePadrao.cs            # Subclasse (LSP)
│   │   ├── ContaCorrenteUniversitaria.cs     # Subclasse (LSP)
│   │   ├── ServicoBancario.cs
│   │   └── ContaServico.cs                   # Entidade associativa N:N
│   ├── Interfaces/
│   │   ├── IClienteRepository.cs             # ISP + DIP
│   │   ├── IContaRepository.cs               # ISP + DIP
│   │   ├── IServicoRepository.cs             # ISP + DIP
│   │   ├── IContaServicoRepository.cs        # ISP + DIP
│   │   └── ITarifaCalculator.cs              # OCP + DIP
│   ├── Repositories/
│   │   ├── MySqlConnectionFactory.cs
│   │   ├── MySqlClienteRepository.cs         # SRP
│   │   ├── MySqlContaRepository.cs           # SRP
│   │   ├── MySqlServicoRepository.cs         # SRP
│   │   ├── MySqlContaServicoRepository.cs    # SRP
│   │   └── InMemoryRepositories.cs           # Implementação em memória (Testes & Fallback)
│   ├── Services/
│   │   ├── ContaService.cs                   # Regras de negócio (SRP + DIP)
│   │   └── TarifaPadraoCalculator.cs         # TarifaPadraoCalculator e TarifaVipPorSaldoCalculator (OCP)
│   ├── Controllers/
│   │   ├── ClienteController.cs
│   │   ├── ContaController.cs
│   │   └── ServicoController.cs
│   ├── Views/
│   │   ├── FrmPrincipal.cs                   # Dashboard e menu principal
│   │   ├── FrmClientes.cs                    # CRUD de clientes com DataGridView
│   │   ├── FrmContas.cs                      # CRUD de contas + Depósito/Saque
│   │   └── FrmServicosConta.cs               # Gestão visual do relacionamento N:N e cálculo OCP
│   └── Program.cs                            # Composition Root (Injeção de Dependência)
└── ProjetoSOLID.Tests/
    └── ContaServiceTests.cs                  # Testes unitários automatizados com xUnit
```

---

## 3. Onde Cada Princípio SOLID Está Aplicado no Código

| Letra | Princípio | Onde e Como foi Aplicado |
| :---: | :--- | :--- |
| **S** | **Single Responsibility Principle (SRP)** | • **Repositories** (`MySqlClienteRepository`, `MySqlContaRepository`, `MySqlServicoRepository`, `MySqlContaServicoRepository`) lidam **exclusivamente** com SQL e persistência.<br>• **Services** (`ContaService`) concentra **exclusivamente** as validações e regras de negócio (bloqueio de CPF/conta duplicada, bloqueio de saque acima do saldo, bloqueio de vínculo N:N duplicado).<br>• **Views** (`FrmPrincipal`, `FrmClientes`, `FrmContas`, `FrmServicosConta`) cuidam **apenas** da interface gráfica Windows Forms, sem nenhuma query SQL nos Forms. |
| **O** | **Open/Closed Principle (OCP)** | • A interface `ITarifaCalculator` define o contrato de cálculo do custo mensal da conta e seus serviços N:N.<br>• `TarifaPadraoCalculator` calcula a taxa base da modalidade + serviços com desconto.<br>• `TarifaVipPorSaldoCalculator` estende o sistema adicionando isenção para contas com saldo $\ge$ R\$ 10.000,00 **sem modificar uma única linha** do `ContaService` ou dos `Controllers`. |
| **L** | **Liskov Substitution Principle (LSP)** | • `ContaCorrentePadrao` e `ContaCorrenteUniversitaria` herdam da classe abstrata `ContaCorrente`.<br>• Ambas honram integralmente os contratos de `Depositar(valor)` e `Sacar(valor)` da classe base, sem enfraquecer pós-condições, sem permitir saldo negativo e podendo substituir `ContaCorrente` em qualquer fluxo polimórfico. |
| **I** | **Interface Segregation Principle (ISP)** | • Em vez de uma interface monolítica `IRepositoryGeral`, os contratos foram segregados em interfaces enxutas e coesas: `IClienteRepository`, `IContaRepository`, `IServicoRepository`, `IContaServicoRepository` e `ITarifaCalculator`. |
| **D** | **Dependency Inversion Principle (DIP)** | • Módulos de alto nível (`ContaService`, `ClienteController`, `ContaController`, `ServicoController`) dependem **apenas de abstrações (interfaces)** recebidas por injeção de dependência no construtor.<br>• Isso permite alternar entre MySQL (`MySql*Repository`) e Memória (`InMemory*Repository`) no `Program.cs` e nos testes unitários `xUnit` sem alterar nenhuma classe de negócio. |

---

## 4. Como Configurar o Banco MySQL e Executar o Projeto

### Passo 1: Executar o script `database.sql`
No MySQL Workbench, DBeaver ou terminal MySQL, execute o arquivo `database.sql` localizado na raiz do repositório:

```bash
mysql -u root -p < database.sql
```

O script criará automaticamente o banco `db_banco_solid`, as tabelas `clientes`, `contas`, `servicos` e `conta_servicos` (com chaves primárias compostas e chaves estrangeiras) e inserirá os registros iniciais.

> **String de conexão padrão**:
> `Server=localhost;Port=3306;Database=db_banco_solid;Uid=root;Pwd=;`
> *(Você também pode customizar definindo a variável de ambiente `BANCO_SOLID_CONN`)*
> **Fallback Inteligente**: Caso o servidor MySQL não esteja ativo na máquina, o `Program.cs` detecta automaticamente e inicia com os repositórios em memória pré-carregados com os mesmos dados iniciais do `database.sql`.

### Passo 2: Compilar, Testar e Executar via CLI (.NET 8)

```bash
# 1. Compilar toda a solução
dotnet build

# 2. Executar os testes automatizados (xUnit)
dotnet test

# 3. Iniciar a aplicação Windows Forms
dotnet run --project ProjetoSOLID/ProjetoSOLID.csproj
```
