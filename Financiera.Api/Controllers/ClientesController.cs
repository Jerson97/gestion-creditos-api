using Financiera.Api.DTOs;
using Financiera.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Financiera.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpPost]
        public async Task<IActionResult> CrearCliente([FromBody] ClienteCreateDto dto)
        {
            try
            {
                await _clienteService.CrearClienteAsync(dto);

                return Ok(new
                {
                    mensaje = "Cliente registrado correctamente."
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
        public async Task<IActionResult> ObtenerClientes()
        {
            var clientes = await _clienteService.ObtenerClientesAsync();
            return Ok(clientes);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObtenerClientePorId(Guid id)
        {
            var cliente = await _clienteService.ObtenerClientePorIdAsync(id);

            if (cliente is null)
                return NotFound(new { message = "Cliente no encontrado." });

            return Ok(cliente);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DesactivarCliente(Guid id)
        {
            try
            {
                await _clienteService.DesactivarClienteAsync(id);

                return Ok(new
                {
                    mensaje = "Cliente desactivado correctamente."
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
    }
}
