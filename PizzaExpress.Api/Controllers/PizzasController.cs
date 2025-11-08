using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PizzaExpress.Api.DTOs;
using PizzaExpress.Core.Entities;
using PizzaExpress.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PizzaExpress.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PizzasController : ControllerBase
    {
        private readonly IPizzaService _pizzaService;
        private readonly IMapper _mapper;

        public PizzasController(IPizzaService pizzaService, IMapper mapper)
        {
            _pizzaService = pizzaService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PizzaDto>>> GetPizzas()
        {
            var pizzas = await _pizzaService.GetAllPizzasAsync();
            var pizzaDtos = _mapper.Map<IEnumerable<PizzaDto>>(pizzas);
            return Ok(pizzaDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PizzaDto>> GetPizza(int id)
        {
            var pizza = await _pizzaService.GetPizzaByIdAsync(id);

            if (pizza == null)
            {
                return NotFound();
            }

            var pizzaDto = _mapper.Map<PizzaDto>(pizza);
            return Ok(pizzaDto);
        }

        [HttpPost]
        public async Task<ActionResult<PizzaDto>> CreatePizza(CreateOrUpdatePizzaDto pizzaDto)
        {
            var pizza = _mapper.Map<Pizza>(pizzaDto);
            var createdPizza = await _pizzaService.AddPizzaAsync(pizza);
            var createdPizzaDto = _mapper.Map<PizzaDto>(createdPizza);
            return CreatedAtAction(nameof(GetPizza), new { id = createdPizzaDto.Id }, createdPizzaDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePizza(int id, CreateOrUpdatePizzaDto pizzaDto)
        {
            var existingPizza = await _pizzaService.GetPizzaByIdAsync(id);
            if (existingPizza == null)
            {
                return NotFound();
            }

            _mapper.Map(pizzaDto, existingPizza);
            await _pizzaService.UpdatePizzaAsync(existingPizza);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePizza(int id)
        {
            var pizza = await _pizzaService.GetPizzaByIdAsync(id);
            if (pizza == null)
            {
                return NotFound();
            }

            await _pizzaService.DeletePizzaAsync(id);
            return NoContent();
        }
    }
}
