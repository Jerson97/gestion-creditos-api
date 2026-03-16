using Financiera.Api.DTOs;
using Financiera.Api.Models;
using Financiera.Api.Repositories.Interfaces;
using Financiera.Api.Services.Interfaces;

namespace Financiera.Api.Services.Implementations
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task CrearClienteAsync(ClienteCreateDto dto)
        {
            var cliente = new Cliente
            {
                Id = Guid.NewGuid(),
                NombreCompleto = dto.NombreCompleto,
                Dni = dto.Dni,
                Correo = dto.Correo,
                Telefono = dto.Telefono,
                Estado = true
            };

            await _clienteRepository.InsertAsync(cliente);
        }

        public async Task<IEnumerable<Cliente>> ObtenerClientesAsync()
        {
            return await _clienteRepository.GetAllAsync();
        }

        public async Task<Cliente?> ObtenerClientePorIdAsync(Guid id)
        {
            return await _clienteRepository.GetByIdAsync(id);
        }
    }
}
