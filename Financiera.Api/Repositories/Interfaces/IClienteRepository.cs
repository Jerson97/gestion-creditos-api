using Financiera.Api.Models;

namespace Financiera.Api.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        Task InsertAsync(Cliente cliente);
        Task<IEnumerable<Cliente>> GetAllAsync();
        Task<Cliente?> GetByIdAsync(Guid id);
        Task DesactivarAsync(Guid id);
    }
}
