using Financiera.Api.DTOs;

namespace Financiera.Api.Services.Interfaces
{
    public interface ICreditoService
    {
        Task<string> CrearCreditoAsync(CreditoCreateDto dto);
        Task<IEnumerable<CreditoResponseDto>> ObtenerTodosAsync();
        Task<IEnumerable<CreditoResponseDto>> ObtenerPorClienteAsync(Guid clienteId);
        Task<IEnumerable<AmortizacionDto>> GenerarAmortizacionAsync(string codigoCredito);
        Task<CreditoResponseDto?> ObtenerPorCodigoAsync(string codigoCredito);
    }
}