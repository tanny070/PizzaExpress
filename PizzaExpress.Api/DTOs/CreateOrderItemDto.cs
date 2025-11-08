using System.ComponentModel.DataAnnotations;

namespace PizzaExpress.Api.DTOs
{
    public class CreateOrderItemDto
    {
        [Required(ErrorMessage = "Pizza ID is required for an order item.")]
        public int PizzaId { get; set; }

        [Required(ErrorMessage = "Quantity is required for an order item.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}
