using Financiera.Api.DTOs;
using Financiera.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financiera.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CreditosController : ControllerBase
    {
        private readonly ICreditoService _creditoService;

        public CreditosController(ICreditoService creditoService)
        {
            _creditoService = creditoService;
        }

        [HttpPost]
        public async Task<IActionResult> CrearCredito([FromBody] CreditoCreateDto dto)
        {
            try
            {
                var codigoCredito = await _creditoService.CrearCreditoAsync(dto);

                return Ok(new
                {
                    mensaje = "Crédito registrado correctamente.",
                    codigoCredito = codigoCredito
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var creditos = await _creditoService.ObtenerTodosAsync();

            return Ok(creditos);
        }

        [HttpGet("cliente/{clienteId:guid}")]
        public async Task<IActionResult> ObtenerPorCliente(Guid clienteId)
        {
            var creditos = await _creditoService.ObtenerPorClienteAsync(clienteId);

            return Ok(creditos);
        }

        [HttpGet("{codigoCredito}/amortizacion")]
        public async Task<IActionResult> ObtenerAmortizacion(string codigoCredito)
        {
            var tabla = await _creditoService.GenerarAmortizacionAsync(codigoCredito);

            return Ok(tabla);
        }

        [HttpGet("{codigoCredito}")]
        public async Task<IActionResult> ObtenerPorCodigo(string codigoCredito)
        {
            var credito = await _creditoService.ObtenerPorCodigoAsync(codigoCredito);

            if (credito == null)
                return NotFound(new { mensaje = "Crédito no encontrado." });

            return Ok(credito);
        }
    }
}