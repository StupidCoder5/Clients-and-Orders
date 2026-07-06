using Clients_and_Orders.Models;
using Clients_and_Orders.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clients_and_Orders.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;

        public OrderController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] DateTime? Date,
            [FromQuery] OrderStatus? Status,
            [FromQuery] int? ClientId,
            [FromQuery] int? sum = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var orders = await _orderRepository.GetAllAsync(Date, Status, ClientId, sum, page, pageSize);
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Order order)
        {
            await _orderRepository.CreateAsync(order);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Order order)
        {
            if (id != order.Id)
                return BadRequest();
            await _orderRepository.UpdateAsync(order);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _orderRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("birthday-sum")]
        public async Task<IActionResult> GetBirthdayOrdersSum()
        {
            var result = await _orderRepository.GetBirthdayOrdersSumAsync();
            return Ok(result);
        }

        [HttpGet("hourly-avg")]
        public async Task<IActionResult> GetHourlyAvgCheck()
        {
            var result = await _orderRepository.GetHourlyAvgCheckAsync();
            return Ok(result);
        }
    }
}
