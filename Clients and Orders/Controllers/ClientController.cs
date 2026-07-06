using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Clients_and_Orders.Models;
using Clients_and_Orders.Repository;

namespace Clients_and_Orders.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;

        public ClientController(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? Surname,
            [FromQuery] string? Name,
            [FromQuery] DateOnly? DateOfBirth,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var clients = await _clientRepository.GetAllAsync(Surname, Name, DateOfBirth, page, pageSize);
            return Ok(clients);
        }
            
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);
                if (client == null)
                {
                    return NotFound();
                }
                return Ok(client);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Client client)
        {
            await _clientRepository.CreateAsync(client);
            return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Client client)
        {
            if (id != client.Id)
                return BadRequest();
            await _clientRepository.UpdateAsync(client);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _clientRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
