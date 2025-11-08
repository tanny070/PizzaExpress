using AutoMapper;
using PizzaExpress.Api.DTOs;
using PizzaExpress.Core.Entities;
using PizzaExpress.Core.Enum;

namespace PizzaExpress.Api.MappingProfiles
{
    public class AutoMappingProfile : Profile
    {
        public AutoMappingProfile()
        {
            CreateMap<Pizza, PizzaDto>().ReverseMap();
            CreateMap<CreateOrUpdatePizzaDto, Pizza>();

            CreateMap<Customer, CustomerDto>().ReverseMap();
            CreateMap<CreateOrUpdateCustomerDto, Customer>();

            CreateMap<OrderItem, OrderItemDto>();
            CreateMap<CreateOrderItemDto, OrderItem>();

            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.Customer))
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.OrderItems));
            CreateMap<CreateOrderDto, Order>()
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.OrderItems));
            CreateMap<OrderStatus, string>().ConvertUsing(os => os.ToString());
            CreateMap<string, OrderStatus>().ConvertUsing(str => (OrderStatus)Enum.Parse(typeof(OrderStatus), str));
        }
    }
}
