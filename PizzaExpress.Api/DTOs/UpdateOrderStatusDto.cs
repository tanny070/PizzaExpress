using PizzaExpress.Core.Enum;
using System.ComponentModel.DataAnnotations;

namespace PizzaExpress.Api.DTOs
{
    public class UpdateOrderStatusDto
    {
        [Required(ErrorMessage = "New status is required.")]
        [Range(0, 3, ErrorMessage = "Invalid order status value.")]
        public OrderStatus NewStatus { get; set; }
    }
}
