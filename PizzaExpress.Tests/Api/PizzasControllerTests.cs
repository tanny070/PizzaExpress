using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PizzaExpress.Api.Controllers;
using PizzaExpress.Api.DTOs;
using PizzaExpress.Api.MappingProfiles;
using PizzaExpress.Core.Entities;
using PizzaExpress.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace PizzaExpress.Tests.Api
{
    public class PizzasControllerTests
    {
        private readonly Mock<IPizzaService> _mockPizzaService;
        private readonly PizzasController _controller;
        private readonly IMapper _mapper;

        public PizzasControllerTests()
        {
            _mockPizzaService = new Mock<IPizzaService>();
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new AutoMappingProfile());
            });
            _mapper = mapperConfig.CreateMapper();
            _controller = new PizzasController(_mockPizzaService.Object, _mapper);
        }

        [Fact]
        public async Task GetPizzas_ReturnsOkResult_WithListOfPizzaDtos()
        {
            var pizzas = new List<Pizza>
            {
                new Pizza { Id = 1, Name = "Margherita", Ingredients = "Classic", Price = 10.00M },
                new Pizza { Id = 2, Name = "Pepperoni", Ingredients = "Spicy", Price = 12.00M }
            };
            _mockPizzaService.Setup(service => service.GetAllPizzasAsync())
                             .ReturnsAsync(pizzas);

            var result = await _controller.GetPizzas();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnPizzaDtos = Assert.IsType<List<PizzaDto>>(okResult.Value);
            Assert.Equal(2, returnPizzaDtos.Count);
            Assert.Equal("Margherita", returnPizzaDtos[0].Name);
        }

        [Fact]
        public async Task GetPizza_ReturnsOkResult_WithPizzaDto()
        {
            var pizza = new Pizza { Id = 1, Name = "Margherita", Ingredients = "Classic", Price = 10.00M };
            _mockPizzaService.Setup(service => service.GetPizzaByIdAsync(1))
                             .ReturnsAsync(pizza);

            var result = await _controller.GetPizza(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnPizzaDto = Assert.IsType<PizzaDto>(okResult.Value);
            Assert.Equal(1, returnPizzaDto.Id);
            Assert.Equal("Margherita", returnPizzaDto.Name);
        }

        [Fact]
        public async Task GetPizza_ReturnsNotFound_WhenPizzaDoesNotExist()
        {
            _mockPizzaService.Setup(service => service.GetPizzaByIdAsync(99))
                             .ReturnsAsync((Pizza)null);

            var result = await _controller.GetPizza(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreatePizza_ReturnsCreatedAtAction_WithPizzaDto()
        {
            var createPizzaDto = new CreateOrUpdatePizzaDto { Name = "Veggie", Ingredients = "Healthy", Price = 11.50M };
            _mockPizzaService.Setup(service => service.AddPizzaAsync(It.IsAny<Pizza>()))
                             .ReturnsAsync((Pizza p) => { p.Id = 3; return p; });

            var result = await _controller.CreatePizza(createPizzaDto);

            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnPizzaDto = Assert.IsType<PizzaDto>(createdAtActionResult.Value);

            Assert.Equal(nameof(PizzasController.GetPizza), createdAtActionResult.ActionName);
            Assert.Equal(3, createdAtActionResult.RouteValues["id"]);

            Assert.Equal(3, returnPizzaDto.Id);
            Assert.Equal("Veggie", returnPizzaDto.Name);
            Assert.Equal(11.50M, returnPizzaDto.Price);

            _mockPizzaService.Verify(service => service.AddPizzaAsync(It.Is<Pizza>(p =>
                p.Name == createPizzaDto.Name &&
                p.Ingredients == createPizzaDto.Ingredients &&
                p.Price == createPizzaDto.Price
            )), Times.Once);
        }

        [Fact]
        public async Task UpdatePizza_ReturnsNoContent_WhenSuccessful()
        {
            var existingPizza = new Pizza { Id = 1, Name = "Margherita", Ingredients = "Classic", Price = 10.00M };
            var updatePizzaDto = new CreateOrUpdatePizzaDto { Name = "Margherita Updated", Ingredients = "New Description", Price = 10.50M };

            _mockPizzaService.Setup(service => service.GetPizzaByIdAsync(1))
                             .ReturnsAsync(existingPizza);
            _mockPizzaService.Setup(service => service.UpdatePizzaAsync(It.IsAny<Pizza>()))
                             .Returns(Task.CompletedTask);

            var result = await _controller.UpdatePizza(1, updatePizzaDto);

            Assert.IsType<NoContentResult>(result);

            _mockPizzaService.Verify(service => service.UpdatePizzaAsync(It.Is<Pizza>(p =>
                p.Id == 1 &&
                p.Name == updatePizzaDto.Name &&
                p.Ingredients == updatePizzaDto.Ingredients &&
                p.Price == updatePizzaDto.Price
            )), Times.Once);
        }

        [Fact]
        public async Task UpdatePizza_ReturnsNotFound_WhenPizzaDoesNotExist()
        {
            var updatePizzaDto = new CreateOrUpdatePizzaDto { Name = "Margherita Updated", Ingredients = "New Description", Price = 10.50M };
            _mockPizzaService.Setup(service => service.GetPizzaByIdAsync(99))
                             .ReturnsAsync((Pizza)null);

            var result = await _controller.UpdatePizza(99, updatePizzaDto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeletePizza_ReturnsNoContent_WhenSuccessful()
        {
            var existingPizza = new Pizza { Id = 1, Name = "Margherita", Ingredients = "Classic", Price = 10.00M };
            _mockPizzaService.Setup(service => service.GetPizzaByIdAsync(1))
                             .ReturnsAsync(existingPizza);
            _mockPizzaService.Setup(service => service.DeletePizzaAsync(1))
                             .Returns(Task.CompletedTask);

            var result = await _controller.DeletePizza(1);

            Assert.IsType<NoContentResult>(result);

            _mockPizzaService.Verify(service => service.DeletePizzaAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeletePizza_ReturnsNotFound_WhenPizzaDoesNotExist()
        {
            _mockPizzaService.Setup(service => service.GetPizzaByIdAsync(99))
                             .ReturnsAsync((Pizza)null);

            var result = await _controller.DeletePizza(99);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
