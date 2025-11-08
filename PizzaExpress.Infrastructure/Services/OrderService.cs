using Microsoft.EntityFrameworkCore;
using PizzaExpress.Core.Entities;
using PizzaExpress.Core.Enum;
using PizzaExpress.Core.Interfaces;
using PizzaExpress.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaExpress.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly PizzaExpressDbContext _context;

        public OrderService(PizzaExpressDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                                 .Include(o => o.Customer)
                                 .Include(o => o.OrderItems)
                                 .ThenInclude(oi => oi.Pizza)
                                 .ToListAsync();
        }

        public async Task<Order> GetOrderByIdAsync(int id)
        {
            return await _context.Orders
                                 .Include(o => o.Customer)
                                 .Include(o => o.OrderItems)
                                 .ThenInclude(oi => oi.Pizza)
                                 .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetOrdersAsync(OrderStatus? status)
        {
            if (status != null)
            {
                return await _context.Orders
                                 .Include(o => o.Customer)
                                 .Include(o => o.OrderItems)
                                 .ThenInclude(oi => oi.Pizza)
                                 .Where(o => o.OrderStatus == status)
                                 .ToListAsync();
            }
            else
            {
                return await _context.Orders
                                 .Include(o => o.Customer)
                                 .Include(o => o.OrderItems)
                                 .ThenInclude(oi => oi.Pizza)
                                 .ToListAsync();
            }
            
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            if (await _context.Orders.AnyAsync(o => o.OrderCode == order.OrderCode))
            {
                throw new InvalidOperationException($"Order with code '{order.OrderCode}' already exists.");
            }

            order.OrderDate = DateTime.UtcNow;
            order.OrderStatus = OrderStatus.Registered;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {orderId} not found.");
            }

            order.OrderStatus = newStatus;
            _context.Entry(order).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }
    }
}
