using Financiera.Api.DTOs;
using Financiera.Api.Models;
using Financiera.Api.Repositories.Interfaces;
using Financiera.Api.Services.Interfaces;

namespace Financiera.Api.Services.Implementations
{
    public class CreditoService : ICreditoService
    {
        private readonly ICreditoRepository _creditoRepository;
        private readonly IClienteRepository _clienteRepository;

        public CreditoService(ICreditoRepository creditoRepository, IClienteRepository clienteRepository)
        {
            _creditoRepository = creditoRepository;
            _clienteRepository = clienteRepository;
        }

        public async Task<string> CrearCreditoAsync(CreditoCreateDto dto)
        {
            if (dto.ClienteId == Guid.Empty)
                throw new Exception("Debe seleccionar un cliente.");

            var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);

            if (cliente is null)
                throw new Exception("El cliente indicado no existe.");

            if (dto.MontoPrestamo <= 0)
                throw new Exception("El monto del préstamo debe ser mayor a cero.");

            if (dto.TasaInteresMensual <= 0)
                throw new Exception("La tasa de interés mensual debe ser mayor a cero.");

            if (dto.PlazoMeses <= 0)
                throw new Exception("El plazo en meses debe ser mayor a cero.");

            if (dto.FechaOtorgamiento == default)
                throw new Exception("La fecha de otorgamiento es obligatoria.");

            var codigoCredito = GenerarCodigoCredito();

            var credito = new Credito
            {
                CodigoCredito = codigoCredito,
                ClienteId = dto.ClienteId,
                MontoPrestamo = dto.MontoPrestamo,
                TasaInteresMensual = dto.TasaInteresMensual,
                PlazoMeses = dto.PlazoMeses,
                FechaOtorgamiento = dto.FechaOtorgamiento,
                Estado = true
            };

            await _creditoRepository.InsertAsync(credito);

            return codigoCredito;
        }

        public async Task<IEnumerable<CreditoResponseDto>> ObtenerTodosAsync()
        {
            var creditos = await _creditoRepository.GetAllAsync();

            var resultado = creditos.Select(c => new CreditoResponseDto
            {
                CodigoCredito = c.CodigoCredito,
                ClienteId = c.ClienteId,
                NombreCliente = c.NombreCliente,
                DniCliente = c.DniCliente,
                MontoPrestamo = c.MontoPrestamo,
                TasaInteresMensual = c.TasaInteresMensual,
                PlazoMeses = c.PlazoMeses,
                FechaOtorgamiento = c.FechaOtorgamiento,
                Estado = c.Estado,
                CuotaMensual = CalcularCuota(c.MontoPrestamo, c.TasaInteresMensual, c.PlazoMeses)
            });

            return resultado;
        }

        public async Task<IEnumerable<CreditoResponseDto>> ObtenerPorClienteAsync(Guid clienteId)
        {
            var creditos = await _creditoRepository.GetByClienteIdAsync(clienteId);

            foreach (var credito in creditos)
            {
                credito.CuotaMensual = CalcularCuota(
                    credito.MontoPrestamo,
                    credito.TasaInteresMensual,
                    credito.PlazoMeses);
            }

            return creditos;
        }

        private string GenerarCodigoCredito()
        {
            return $"CR-{DateTime.Now:yyyyMMddHHmmss}";
        }

        private decimal CalcularCuota(decimal monto, decimal tasa, int meses)
        {
            var potencia = Math.Pow((double)(1 + tasa), -meses);

            var cuota = monto * (tasa / (decimal)(1 - potencia));

            return Math.Round(cuota, 2);
        }

        public async Task<IEnumerable<AmortizacionDto>> GenerarAmortizacionAsync(string codigoCredito)
        {
            var credito = await _creditoRepository.GetByCodigoAsync(codigoCredito);

            if (credito == null)
                throw new Exception("Crédito no encontrado");

            var cuota = CalcularCuota(
                credito.MontoPrestamo,
                credito.TasaInteresMensual,
                credito.PlazoMeses);

            var saldo = credito.MontoPrestamo;

            var tabla = new List<AmortizacionDto>();

            for (int mes = 1; mes <= credito.PlazoMeses; mes++)
            {
                var interes = Math.Round(saldo * credito.TasaInteresMensual, 2);

                var capital = cuota - interes;

                if (mes == credito.PlazoMeses)
                {
                    capital = saldo;
                    cuota = capital + interes;
                    saldo = 0;
                }
                else
                {
                    saldo -= capital;
                }

                tabla.Add(new AmortizacionDto
                {
                    NumeroCuota = mes,
                    Cuota = cuota,
                    Interes = interes,
                    AmortizacionCapital = capital,
                    Saldo = saldo
                });
            }

            return tabla;
        }

        public async Task<CreditoResponseDto?> ObtenerPorCodigoAsync(string codigoCredito)
        {
            var credito = await _creditoRepository.GetByCodigoAsync(codigoCredito);

            if (credito == null)
                return null;

            credito.CuotaMensual = CalcularCuota(
            credito.MontoPrestamo,
            credito.TasaInteresMensual,
            credito.PlazoMeses);

            return credito;
        }
    }
}