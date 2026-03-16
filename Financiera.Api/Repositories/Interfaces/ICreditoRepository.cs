using Financiera.Api.Models;

namespace Financiera.Api.Repositories.Interfaces
{
    public interface ICreditoRepository
    {
        Task InsertAsync(Credito credito);
        Task<IEnumerable<Credito>> GetAllAsync();
        Task<Credito?> GetByCodigoAsync(string codigoCredito);
        Task<IEnumerable<Credito>> GetByClienteIdAsync(Guid clienteId);
    }
}