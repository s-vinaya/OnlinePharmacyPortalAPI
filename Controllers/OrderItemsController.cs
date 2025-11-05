using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using ReactPharmacyPortal.Models;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Interfaces.Services;

namespace ReactPharmacyPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemService _orderItemService;
        private readonly IMapper _mapper;

        public OrderItemsController(IOrderItemService orderItemService, IMapper mapper)
        {
            _orderItemService = orderItemService;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<ActionResult<IEnumerable<OrderItemDTO>>> GetOrderItems()
        {
            var orderItems = await _orderItemService.GetAllAsync();
            return Ok(_mapper.Map<IEnumerable<OrderItemDTO>>(orderItems));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<OrderItemDTO>> GetOrderItem(int id)
        {
            var orderItem = await _orderItemService.GetByIdAsync(id);
            if (orderItem == null) return NotFound();
            return Ok(_mapper.Map<OrderItemDTO>(orderItem));
        }

        [HttpGet("order/{orderId}")]
        [Authorize(Roles = "Admin,Customer,Pharmacist")]
        public async Task<ActionResult<IEnumerable<OrderItemDTO>>> GetOrderItemsByOrder(int orderId)
        {
            var orderItems = await _orderItemService.GetByOrderIdAsync(orderId);
            return Ok(_mapper.Map<IEnumerable<OrderItemDTO>>(orderItems));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<OrderItemDTO>> CreateOrderItem(CreateOrderItemDto orderItemDto)
        {
            var createdOrderItem = await _orderItemService.CreateAsync(orderItemDto);
            return CreatedAtAction(nameof(GetOrderItem), new { id = createdOrderItem.OrderItemId }, createdOrderItem);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> UpdateOrderItem(int id, UpdateOrderItemDto orderItemDto)
        {
            await _orderItemService.UpdateAsync(id, orderItemDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteOrderItem(int id)
        {
            await _orderItemService.DeleteAsync(id);
            return NoContent();
        }
    }
}