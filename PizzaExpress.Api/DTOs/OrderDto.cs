using PizzaExpress.Core.Enum;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PizzaExpress.Api.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderCode { get; set; }
        public CustomerDto Customer { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public OrderStatus OrderStatus { get; set; }
        public DateTime OrderDate { get; set; }
        public ICollection<OrderItemDto> OrderItems { get; set; }
    }
}
