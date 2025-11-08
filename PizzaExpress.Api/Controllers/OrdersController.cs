using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PizzaExpress.Api.DTOs;
using PizzaExpress.Core.Entities;
using PizzaExpress.Core.Enum;
using PizzaExpress.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PizzaExpress.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IPizzaService _pizzaService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService, IPizzaService pizzaService, IMapper mapper)
        {
            _orderService = orderService;
            _pizzaService = pizzaService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders([FromQuery] OrderStatus? status = null)
        {
            IEnumerable<Order> orders = await _orderService.GetOrdersAsync(status);
            
            var orderDtos = _mapper.Map<IEnumerable<OrderDto>>(orders);
            return Ok(orderDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
            {
                return NotFound("Order doesn't exist with the provided id.");
            }

            var orderDto = _mapper.Map<OrderDto>(order);
            return Ok(orderDto);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto createOrderDto)
        {
            foreach (var itemDto in createOrderDto.OrderItems)
            {
                var pizza = await _pizzaService.GetPizzaByIdAsync(itemDto.PizzaId);
                if (pizza == null)
                {
                    return BadRequest($"Pizza with ID {itemDto.PizzaId} not found.");
                }
            }

            var order = _mapper.Map<Order>(createOrderDto);

            try
            {
                var createdOrder = await _orderService.CreateOrderAsync(order);
                var fullCreatedOrder = await _orderService.GetOrderByIdAsync(createdOrder.Id);
                var createdOrderDto = _mapper.Map<OrderDto>(fullCreatedOrder);

                return CreatedAtAction(nameof(GetOrder), new { id = createdOrderDto.Id }, createdOrderDto);
            }
            catch (Exception ex)
            {
                return new ConflictObjectResult(ex.Message);
            }
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, UpdateOrderStatusDto updateStatusDto)
        {
            try
            {
                await _orderService.UpdateOrderStatusAsync(id, updateStatusDto.NewStatus);
                return Ok("Successfull Updated");
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Can't find the order with the provided id.");
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while updating the order status.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound("Order doesn't exist with the provided id.");
            }

            await _orderService.DeleteOrderAsync(id);
            return Ok("Order Deleted Successfully");
        }
    }
}
