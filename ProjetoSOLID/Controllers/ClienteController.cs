using System;
using System.Collections.Generic;
using ProjetoSOLID.Interfaces;
using ProjetoSOLID.Models;
using ProjetoSOLID.Services;

namespace ProjetoSOLID.Controllers
{
    /// <summary>
    /// Controller MVC de Clientes.
    /// DIP: Recebe abstrações via injeção de dependência no construtor.
    /// </summary>
    public class ClienteController
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly ContaService _contaService;

        public ClienteController(IClienteRepository clienteRepository, ContaService contaService)
        {
            _clienteRepository = clienteRepository ?? throw new ArgumentNullException(nameof(clienteRepository));
            _contaService = contaService ?? throw new ArgumentNullException(nameof(contaService));
        }

        public List<Cliente> ListarTodos() => _clienteRepository.ListarTodos();

        public Cliente ObterPorId(int id) => _clienteRepository.ObterPorId(id);

        public Cliente Cadastrar(string nome, string cpf, string email, string telefone) =>
            _contaService.CadastrarCliente(nome, cpf, email, telefone);

        public void Atualizar(int id, string nome, string cpf, string email, string telefone)
        {
            var cliente = new Cliente(id, nome?.Trim(), cpf?.Trim(), email?.Trim(), telefone?.Trim());
            _contaService.AtualizarCliente(cliente);
        }

        public void Remover(int id) => _contaService.RemoverCliente(id);
    }
}
