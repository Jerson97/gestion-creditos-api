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
            await _clienteService.CrearClienteAsync(dto);
            return Ok(new { message = "Cliente registrado correctamente." });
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
    }
}
