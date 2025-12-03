using Microsoft.AspNetCore.Mvc;
using pruebaC.Application.Dtos;
using pruebaC.Application.Service;

namespace pruebaC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteControlller : ControllerBase
    {
        private readonly ClienteService _services;

        public ClienteControlller(ClienteService services)
        {
            _services  = services;
        }

        [HttpGet]
        public async Task<IActionResult> getAll() 
        {
            var client = await _services.GetClientsAsync();
            return Ok(client);

        }

        [HttpPost]
        public async Task<IActionResult> CreateClient([FromBody] CrearClienteDto dto)
        {

            var client = await _services.CrearClientAsync(dto);

            return Ok(client);

        }

        [HttpPut]
        public async Task<IActionResult> UpdateClient([FromBody] ActualizarClienteDto dto)
        {
            var client = await _services.UpdateClientAsync(dto);
            return Ok(client);

        }

        [HttpDelete]
        public async Task<IActionResult> DeleteClient(int id) {

            var client = await _services.DeleteClienteAsync(id);
            return Ok(client);
        }

    }
}
