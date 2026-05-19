using Financiera.Api.DTOs;
using Financiera.Api.Models;

namespace Financiera.Api.Services.Interfaces
{
    public interface IClienteService
    {
        Task CrearClienteAsync(ClienteCreateDto dto);
        Task<IEnumerable<Cliente>> ObtenerClientesAsync();
        Task<Cliente?> ObtenerClientePorIdAsync(Guid id);
        Task DesactivarClienteAsync(Guid id);
    }
}
