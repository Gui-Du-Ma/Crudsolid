-- ============================================================================
-- Script de Criação do Banco de Dados: db_banco_solid
-- Sistema Bancário de Gestão de Contas Correntes e Serviços Bancários (SOLID)
-- Relacionamento 1:N (Cliente -> Contas) e N:N (Contas <-> Serviços Bancários)
-- ============================================================================

CREATE DATABASE IF NOT EXISTS db_banco_solid
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE db_banco_solid;

-- 1. Tabela de Clientes
CREATE TABLE IF NOT EXISTS clientes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(150) NOT NULL,
    cpf VARCHAR(14) NOT NULL UNIQUE,
    email VARCHAR(150) NOT NULL,
    telefone VARCHAR(25) NOT NULL,
    criado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 2. Tabela de Contas Correntes (com suporte a herança Padrão / Universitária via tipo_conta)
CREATE TABLE IF NOT EXISTS contas (
    id INT AUTO_INCREMENT PRIMARY KEY,
    numero_conta VARCHAR(20) NOT NULL UNIQUE,
    agencia VARCHAR(10) NOT NULL,
    saldo DECIMAL(15, 2) NOT NULL DEFAULT 0.00,
    tipo_conta VARCHAR(30) NOT NULL DEFAULT 'Padrao', -- 'Padrao' ou 'Universitaria'
    cliente_id INT NOT NULL,
    criado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_contas_cliente FOREIGN KEY (cliente_id)
        REFERENCES clientes(id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 3. Tabela de Catálogo de Serviços e Pacotes Bancários
CREATE TABLE IF NOT EXISTS servicos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(120) NOT NULL UNIQUE,
    descricao VARCHAR(300) NOT NULL,
    taxa_mensal DECIMAL(10, 2) NOT NULL DEFAULT 0.00
) ENGINE=InnoDB;

-- 4. Tabela Associativa N:N entre Contas e Serviços Bancários
CREATE TABLE IF NOT EXISTS conta_servicos (
    conta_id INT NOT NULL,
    servico_id INT NOT NULL,
    data_adesao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    taxa_contratada DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    ativo TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (conta_id, servico_id),
    CONSTRAINT fk_conta_servicos_conta FOREIGN KEY (conta_id)
        REFERENCES contas(id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    CONSTRAINT fk_conta_servicos_servico FOREIGN KEY (servico_id)
        REFERENCES servicos(id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ============================================================================
-- Carga Inicial de Dados (Seeds)
-- ============================================================================

INSERT IGNORE INTO clientes (id, nome, cpf, email, telefone) VALUES
(1, 'Ana Carolina Mendes', '123.456.789-01', 'ana.mendes@email.com', '(11) 98765-4321'),
(2, 'Bruno Henrique Costa', '234.567.890-12', 'bruno.costa@email.com', '(11) 97654-3210'),
(3, 'Carla Souza Oliveira', '345.678.901-23', 'carla.oliveira@email.com', '(21) 99887-6655');

INSERT IGNORE INTO contas (id, numero_conta, agencia, saldo, tipo_conta, cliente_id) VALUES
(1, '10025-8', '0001', 4850.00, 'Padrao', 1),
(2, '20490-3', '0001', 920.50, 'Universitaria', 2),
(3, '30811-7', '0002', 12400.00, 'Padrao', 3);

INSERT IGNORE INTO servicos (id, nome, descricao, taxa_mensal) VALUES
(1, 'Cartão Platinum', 'Cartão de crédito internacional com programa de pontos e sala VIP', 49.90),
(2, 'Seguro Residencial', 'Assistência 24h para chaveiro, encanador, eletricista e cobertura contra danos', 29.50),
(3, 'Pix Ilimitado Empresarial/VIP', 'Transferências prioritárias com seguro transacional contra fraude', 14.90),
(4, 'Cheque Especial Plus', 'Limite emergencial pré-aprovado com 10 dias sem juros por mês', 19.90),
(5, 'Investimento Automático CDI', 'Aplicação e resgate automático do saldo parado rendendo 102% do CDI', 9.90),
(6, 'Tag Pedágio e Estacionamento', 'Passagem livre sem mensalidade adicional em pedágios e shoppings', 12.00);

INSERT IGNORE INTO conta_servicos (conta_id, servico_id, data_adesao, taxa_contratada, ativo) VALUES
(1, 1, '2026-01-15 10:30:00', 49.90, 1),
(1, 2, '2026-01-20 14:15:00', 29.50, 1),
(1, 5, '2026-02-01 09:00:00', 9.90, 1),
(2, 5, '2026-02-10 11:20:00', 9.90, 1),
(2, 6, '2026-02-12 16:45:00', 12.00, 1),
(3, 1, '2026-01-05 08:00:00', 49.90, 1),
(3, 4, '2026-01-05 08:05:00', 19.90, 1);
