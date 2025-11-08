using Microsoft.EntityFrameworkCore;
using PizzaExpress.Core.Entities;
using PizzaExpress.Core.Interfaces;
using PizzaExpress.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace PizzaExpress.Infrastructure.Services
{
    public class PizzaService : IPizzaService
    {
        private readonly PizzaExpressDbContext _context;

        public PizzaService(PizzaExpressDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pizza>> GetAllPizzasAsync()
        {
            return await _context.Pizzas.ToListAsync();
        }

        public async Task<Pizza> GetPizzaByIdAsync(int id)
        {
            return await _context.Pizzas.FindAsync(id);
        }

        public async Task<Pizza> AddPizzaAsync(Pizza pizza)
        {
            _context.Pizzas.Add(pizza);
            await _context.SaveChangesAsync();
            return pizza;
        }

        public async Task UpdatePizzaAsync(Pizza pizza)
        {
            _context.Entry(pizza).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeletePizzaAsync(int id)
        {
            var pizza = await _context.Pizzas.FindAsync(id);
            if (pizza != null)
            {
                _context.Pizzas.Remove(pizza);
                await _context.SaveChangesAsync();
            }
        }
    }
}
