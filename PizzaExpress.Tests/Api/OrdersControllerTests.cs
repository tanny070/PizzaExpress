using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PizzaExpress.Api.Controllers;
using PizzaExpress.Api.DTOs;
using PizzaExpress.Api.MappingProfiles;
using PizzaExpress.Core.Entities;
using PizzaExpress.Core.Enum;
using PizzaExpress.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace PizzaExpress.Tests.Api
{
    public class OrdersControllerTests
    {
        private readonly Mock<IOrderService> _mockOrderService;
        private readonly Mock<IPizzaService> _mockPizzaService;
        private readonly IMapper _mapper;
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _mockOrderService = new Mock<IOrderService>();
            _mockPizzaService = new Mock<IPizzaService>();
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new AutoMappingProfile());
            });
            _mapper = mapperConfig.CreateMapper();
            _controller = new OrdersController(_mockOrderService.Object, _mockPizzaService.Object, _mapper);
        }

        [Fact]
        public async Task GetOrders_ReturnsOkResult_WithListOfOrderDtos()
        {
            var orders = new List<Order>
            {
                new Order
                {
                    Id = 1, OrderCode = "ORD001", OrderStatus = OrderStatus.Registered, OrderDate = DateTime.UtcNow,
                    Customer = new Customer { Id = 101, Name = "John Doe", Address = "123 Main St", Phone = "555-1234" },
                    OrderItems = new List<OrderItem>
                    {
                        new OrderItem { Id = 1001, PizzaId = 1, Quantity = 1, Pizza = new Pizza { Id = 1, Name = "Margherita", Ingredients = "Classic", Price = 10.00M } }
                    }
                },
                new Order
                {
                    Id = 2, OrderCode = "ORD002", OrderStatus = OrderStatus.Preparation, OrderDate = DateTime.UtcNow.AddMinutes(10),
                    Customer = new Customer { Id = 102, Name = "Jane Smith", Address = "456 Oak Ave", Phone = "555-5678" },
                     OrderItems = new List<OrderItem>
                    {
                        new OrderItem { Id = 1002, PizzaId = 2, Quantity = 2, Pizza = new Pizza { Id = 2, Name = "Pepperoni", Ingredients = "Spicy", Price = 12.00M } }
                    }
                }
            };
            _mockOrderService.Setup(service => service.GetOrdersAsync(null))
                             .ReturnsAsync(orders);

            var result = await _controller.GetOrders();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnOrderDtos = Assert.IsType<List<OrderDto>>(okResult.Value);
            Assert.Equal(2, returnOrderDtos.Count);
            Assert.Equal("ORD001", returnOrderDtos[0].OrderCode);
            Assert.Equal("John Doe", returnOrderDtos[0].Customer.Name);
            Assert.Equal(1, returnOrderDtos[0].OrderItems.Count);
            Assert.Equal("Margherita", returnOrderDtos[0].OrderItems.First().Pizza.Name);
        }

        [Fact]
        public async Task GetOrders_ReturnsOkResult_WithFilteredOrderDtos()
        {
            var orders = new List<Order>
            {
                new Order
                {
                    Id = 1, OrderCode = "ORD001", OrderStatus = OrderStatus.Registered, OrderDate = DateTime.UtcNow,
                    Customer = new Customer { Id = 101, Name = "John Doe" },
                    OrderItems = new List<OrderItem>
                    {
                        new OrderItem { Id = 1001, PizzaId = 1, Quantity = 1, Pizza = new Pizza { Id = 1, Name = "Margherita", Price = 10.00M } }
                    }
                }
            };
            _mockOrderService.Setup(service => service.GetOrdersAsync(OrderStatus.Registered))
                             .ReturnsAsync(orders);

            var result = await _controller.GetOrders(OrderStatus.Registered);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnOrderDtos = Assert.IsType<List<OrderDto>>(okResult.Value);
            Assert.Single(returnOrderDtos);
            Assert.Equal("ORD001", returnOrderDtos[0].OrderCode);
            Assert.Equal(OrderStatus.Registered, returnOrderDtos[0].OrderStatus);
        }


        [Fact]
        public async Task GetOrder_ReturnsOkResult_WithOrderDto()
        {
            var order = new Order
            {
                Id = 1,
                OrderCode = "ORD001",
                OrderStatus = OrderStatus.Registered,
                OrderDate = DateTime.UtcNow,
                Customer = new Customer { Id = 101, Name = "John Doe", Address = "123 Main St", Phone = "555-1234" },
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { Id = 1001, PizzaId = 1, Quantity = 1, Pizza = new Pizza { Id = 1, Name = "Margherita", Ingredients = "Classic", Price = 10.00M } }
                }
            };
            _mockOrderService.Setup(service => service.GetOrderByIdAsync(1))
                             .ReturnsAsync(order);

            var result = await _controller.GetOrder(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnOrderDto = Assert.IsType<OrderDto>(okResult.Value);
            Assert.Equal(1, returnOrderDto.Id);
            Assert.Equal("ORD001", returnOrderDto.OrderCode);
            Assert.Equal("John Doe", returnOrderDto.Customer.Name);
            Assert.Single(returnOrderDto.OrderItems);
            Assert.Equal("Margherita", returnOrderDto.OrderItems.First().Pizza.Name);
        }

        [Fact]
        public async Task GetOrder_ReturnsNotFound_WhenOrderDoesNotExist()
        {
            _mockOrderService.Setup(service => service.GetOrderByIdAsync(99))
                             .ReturnsAsync((Order)null);

            var result = await _controller.GetOrder(99);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateOrder_ReturnsCreatedAtAction_WithOrderDto()
        {
            var createOrderDto = new CreateOrderDto
            {
                OrderCode = "NEWORD001",
                CustomerId = 101,
                OrderItems = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto { PizzaId = 1, Quantity = 2 }
                }
            };

            _mockPizzaService.Setup(service => service.GetPizzaByIdAsync(1))
                             .ReturnsAsync(new Pizza { Id = 1, Name = "Margherita", Price = 10.00M });

            _mockOrderService.Setup(service => service.CreateOrderAsync(It.IsAny<Order>()))
                             .ReturnsAsync((Order o) =>
                             {
                                 o.Id = 3;
                                 o.OrderStatus = OrderStatus.Registered;
                                 o.OrderDate = DateTime.UtcNow;
                                 o.Customer = new Customer { Id = o.CustomerId, Name = "Mock Customer" };
                                 foreach (var item in o.OrderItems)
                                 {
                                     item.Id = 2001;
                                     item.Pizza = new Pizza { Id = item.PizzaId, Name = "Mock Pizza", Price = 0 };
                                 }
                                 return o;
                             });

            _mockOrderService.Setup(service => service.GetOrderByIdAsync(3))
                            .ReturnsAsync((int id) => new Order
                            {
                                Id = id,
                                OrderCode = "NEWORD001",
                                OrderStatus = OrderStatus.Registered,
                                OrderDate = DateTime.UtcNow,
                                Customer = new Customer { Id = 101, Name = "Mock Customer" },
                                OrderItems = new List<OrderItem>
                                {
                                     new OrderItem { Id = 2001, OrderId = id, PizzaId = 1, Quantity = 2, Pizza = new Pizza { Id = 1, Name = "Mock Pizza", Price = 0 } }
                                }
                            });


            var result = await _controller.CreateOrder(createOrderDto);

            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnOrderDto = Assert.IsType<OrderDto>(createdAtActionResult.Value);

            Assert.Equal(nameof(OrdersController.GetOrder), createdAtActionResult.ActionName);
            Assert.Equal(3, createdAtActionResult.RouteValues["id"]);

            Assert.Equal(3, returnOrderDto.Id);
            Assert.Equal("NEWORD001", returnOrderDto.OrderCode);
            Assert.Equal(OrderStatus.Registered, returnOrderDto.OrderStatus);
            Assert.Single(returnOrderDto.OrderItems);
            Assert.Equal(2, returnOrderDto.OrderItems.First().Quantity);
            Assert.Equal("Mock Customer", returnOrderDto.Customer.Name);
            Assert.Equal("Mock Pizza", returnOrderDto.OrderItems.First().Pizza.Name);

            _mockOrderService.Verify(service => service.CreateOrderAsync(It.Is<Order>(o =>
                o.OrderCode == createOrderDto.OrderCode &&
                o.CustomerId == createOrderDto.CustomerId &&
                o.OrderItems.Count == createOrderDto.OrderItems.Count &&
                o.OrderItems.First().PizzaId == createOrderDto.OrderItems.First().PizzaId &&
                o.OrderItems.First().Quantity == createOrderDto.OrderItems.First().Quantity
            )), Times.Once);

            _mockPizzaService.Verify(service => service.GetPizzaByIdAsync(1), Times.Once);

            _mockOrderService.Verify(service => service.GetOrderByIdAsync(3), Times.Once);
        }

        [Fact]
        public async Task CreateOrder_ReturnsBadRequest_WhenPizzaDoesNotExistInOrderItem()
        {
            var createOrderDto = new CreateOrderDto
            {
                OrderCode = "NEWORD002",
                CustomerId = 101,
                OrderItems = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto { PizzaId = 999, Quantity = 1 }
                }
            };

            _mockPizzaService.Setup(service => service.GetPizzaByIdAsync(999))
                             .ReturnsAsync((Pizza)null);

            var result = await _controller.CreateOrder(createOrderDto);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Pizza with ID 999 not found.", badRequestResult.Value);

            _mockPizzaService.Verify(service => service.GetPizzaByIdAsync(999), Times.Once);
            _mockOrderService.Verify(service => service.CreateOrderAsync(It.IsAny<Order>()), Times.Never);
        }


        [Fact]
        public async Task CreateOrder_ReturnsConflict_WhenOrderCodeExists()
        {
            var createOrderDto = new CreateOrderDto
            {
                OrderCode = "EXISTINGORD",
                CustomerId = 101,
                OrderItems = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto { PizzaId = 1, Quantity = 1 }
                }
            };

            _mockPizzaService.Setup(service => service.GetPizzaByIdAsync(It.IsAny<int>()))
                            .ReturnsAsync(new Pizza { Id = 1, Name = "Mock Pizza", Price = 0 });

            _mockOrderService.Setup(service => service.CreateOrderAsync(It.IsAny<Order>()))
                             .ThrowsAsync(new InvalidOperationException("Order with this code already exists."));

            var result = await _controller.CreateOrder(createOrderDto);

            var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);
            Assert.Equal("Order with this code already exists.", conflictResult.Value);

            _mockOrderService.Verify(service => service.CreateOrderAsync(It.IsAny<Order>()), Times.Once);
            _mockPizzaService.Verify(service => service.GetPizzaByIdAsync(It.IsAny<int>()), Times.Once);
        }


        [Fact]
        public async Task UpdateOrderStatus_ReturnsNotFound_WhenOrderDoesNotExist()
        {
            var updateStatusDto = new UpdateOrderStatusDto { NewStatus = OrderStatus.Preparation };
            _mockOrderService.Setup(service => service.UpdateOrderStatusAsync(99, It.IsAny<OrderStatus>()))
                             .ThrowsAsync(new KeyNotFoundException());

            var result = await _controller.UpdateOrderStatus(99, updateStatusDto);

            Assert.IsType<NotFoundObjectResult>(result);

            _mockOrderService.Verify(service => service.UpdateOrderStatusAsync(99, It.IsAny<OrderStatus>()), Times.Once);
        }


        [Fact]
        public async Task DeleteOrder_ReturnsNotFound_WhenOrderDoesNotExist()
        {
            _mockOrderService.Setup(service => service.GetOrderByIdAsync(99))
                             .ReturnsAsync((Order)null);

            var result = await _controller.DeleteOrder(99);

            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
