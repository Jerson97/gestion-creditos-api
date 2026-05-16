using Financiera.Api.DTOs;
using Financiera.Api.Models;

namespace Financiera.Api.Repositories.Interfaces
{
    public interface ICreditoRepository
    {
        Task InsertAsync(Credito credito);
        Task<IEnumerable<CreditoResponseDto>> GetAllAsync();
        Task<CreditoResponseDto?> GetByCodigoAsync(string codigoCredito);
        Task<IEnumerable<CreditoResponseDto>> GetByClienteIdAsync(Guid clienteId);
    }
}