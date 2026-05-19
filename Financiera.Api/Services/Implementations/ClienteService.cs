using System.Text.RegularExpressions;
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
            if (string.IsNullOrWhiteSpace(dto.NombreCompleto))
                throw new Exception("El nombre completo es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.Dni))
                throw new Exception("El DNI es obligatorio.");

            if (dto.Dni.Trim().Length < 8)
                throw new Exception("El DNI debe tener al menos 8 caracteres.");

            if (string.IsNullOrWhiteSpace(dto.Correo))
                throw new Exception("El correo es obligatorio.");

            if (!Regex.IsMatch(dto.Correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("El correo electrónico no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(dto.Telefono))
                throw new Exception("El teléfono es obligatorio.");

            if (dto.Telefono.Trim().Length < 7)
                throw new Exception("El teléfono debe tener al menos 7 caracteres.");

            var cliente = new Cliente
            {
                Id = Guid.NewGuid(),
                NombreCompleto = dto.NombreCompleto.Trim(),
                Dni = dto.Dni.Trim(),
                Correo = dto.Correo.Trim(),
                Telefono = dto.Telefono.Trim(),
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

        public async Task DesactivarClienteAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("El Id del cliente es obligatorio.");

            var cliente = await _clienteRepository.GetByIdAsync(id);

            if (cliente is null)
                throw new Exception("Cliente no encontrado.");

            if (!cliente.Estado)
                throw new Exception("El cliente ya se encuentra desactivado.");

            await _clienteRepository.DesactivarAsync(id);
        }
    }
}
