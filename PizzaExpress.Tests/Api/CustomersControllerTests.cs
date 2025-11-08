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
    public class CustomersControllerTests
    {
        private readonly Mock<ICustomerService> _mockCustomerService;
        private readonly CustomersController _controller;
        private readonly IMapper _mapper;

        public CustomersControllerTests()
        {
            _mockCustomerService = new Mock<ICustomerService>();
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new AutoMappingProfile());
            });
            _mapper = mapperConfig.CreateMapper();
            _controller = new CustomersController(_mockCustomerService.Object, _mapper);
        }

        [Fact]
        public async Task GetCustomers_ReturnsOkResult_WithListOfCustomerDtos()
        {
            var customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "John Doe", Address = "123 Main St", Phone = "555-1234" },
                new Customer { Id = 2, Name = "Jane Smith", Address = "456 Oak Ave", Phone = "555-5678" }
            };
            _mockCustomerService.Setup(service => service.GetAllCustomersAsync())
                                .ReturnsAsync(customers);

            var result = await _controller.GetCustomers();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnCustomerDtos = Assert.IsType<List<CustomerDto>>(okResult.Value);
            Assert.Equal(2, returnCustomerDtos.Count);
            Assert.Equal("John Doe", returnCustomerDtos[0].Name);
        }

        [Fact]
        public async Task GetCustomer_ReturnsOkResult_WithCustomerDto()
        {
            var customer = new Customer { Id = 1, Name = "John Doe", Address = "123 Main St", Phone = "555-1234" };
            _mockCustomerService.Setup(service => service.GetCustomerByIdAsync(1))
                                .ReturnsAsync(customer);

            var result = await _controller.GetCustomer(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnCustomerDto = Assert.IsType<CustomerDto>(okResult.Value);
            Assert.Equal(1, returnCustomerDto.Id);
            Assert.Equal("John Doe", returnCustomerDto.Name);
        }

        [Fact]
        public async Task GetCustomer_ReturnsNotFound_WhenCustomerDoesNotExist()
        {
            _mockCustomerService.Setup(service => service.GetCustomerByIdAsync(99))
                                .ReturnsAsync((Customer)null);

            var result = await _controller.GetCustomer(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateCustomer_ReturnsCreatedAtAction_WithCustomerDto()
        {
            var createCustomerDto = new CreateOrUpdateCustomerDto { Name = "Peter Jones", Address = "789 Pine Ln", Phone = "555-9876" };
            _mockCustomerService.Setup(service => service.AddCustomerAsync(It.IsAny<Customer>()))
                                .ReturnsAsync((Customer c) => { c.Id = 3; return c; });

            var result = await _controller.CreateCustomer(createCustomerDto);

            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnCustomerDto = Assert.IsType<CustomerDto>(createdAtActionResult.Value);

            Assert.Equal(nameof(CustomersController.GetCustomer), createdAtActionResult.ActionName);
            Assert.Equal(3, createdAtActionResult.RouteValues["id"]);

            Assert.Equal(3, returnCustomerDto.Id);
            Assert.Equal("Peter Jones", returnCustomerDto.Name);

            _mockCustomerService.Verify(service => service.AddCustomerAsync(It.Is<Customer>(c =>
                c.Name == createCustomerDto.Name &&
                c.Address == createCustomerDto.Address &&
                c.Phone == createCustomerDto.Phone
            )), Times.Once);
        }

        [Fact]
        public async Task UpdateCustomer_ReturnsNoContent_WhenSuccessful()
        {
            var existingCustomer = new Customer { Id = 1, Name = "John Doe", Address = "123 Main St", Phone = "555-1234" };
            var updateCustomerDto = new CreateOrUpdateCustomerDto { Name = "John Doe Updated", Address = "New Address", Phone = "555-0000" };

            _mockCustomerService.Setup(service => service.GetCustomerByIdAsync(1))
                                .ReturnsAsync(existingCustomer);
            _mockCustomerService.Setup(service => service.UpdateCustomerAsync(It.IsAny<Customer>()))
                                .Returns(Task.CompletedTask);

            var result = await _controller.UpdateCustomer(1, updateCustomerDto);

            Assert.IsType<OkObjectResult>(result);

            _mockCustomerService.Verify(service => service.UpdateCustomerAsync(It.Is<Customer>(c =>
                c.Id == 1 &&
                c.Name == updateCustomerDto.Name &&
                c.Address == updateCustomerDto.Address &&
                c.Phone == updateCustomerDto.Phone
            )), Times.Once);
        }

        [Fact]
        public async Task UpdateCustomer_ReturnsNotFound_WhenCustomerDoesNotExist()
        {
            var updateCustomerDto = new CreateOrUpdateCustomerDto { Name = "John Doe Updated", Address = "New Address", Phone = "555-0000" };
            _mockCustomerService.Setup(service => service.GetCustomerByIdAsync(99))
                                .ReturnsAsync((Customer)null);

            var result = await _controller.UpdateCustomer(99, updateCustomerDto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteCustomer_ReturnsNoContent_WhenSuccessful()
        {
            var existingCustomer = new Customer { Id = 1, Name = "John Doe", Address = "123 Main St", Phone = "555-1234" };
            _mockCustomerService.Setup(service => service.GetCustomerByIdAsync(1))
                                .ReturnsAsync(existingCustomer);
            _mockCustomerService.Setup(service => service.DeleteCustomerAsync(1))
                                .Returns(Task.CompletedTask);

            var result = await _controller.DeleteCustomer(1);

            Assert.IsType<OkObjectResult>(result);

            _mockCustomerService.Verify(service => service.DeleteCustomerAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeleteCustomer_ReturnsNotFound_WhenCustomerDoesNotExist()
        {
            _mockCustomerService.Setup(service => service.GetCustomerByIdAsync(99))
                                .ReturnsAsync((Customer)null);

            var result = await _controller.DeleteCustomer(99);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
