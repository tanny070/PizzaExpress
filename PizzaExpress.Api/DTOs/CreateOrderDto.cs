using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PizzaExpress.Api.DTOs
{
    public class CreateOrderDto
    {
        [Required(ErrorMessage = "Order code is required.")]
        [MaxLength(50)]
        public string OrderCode { get; set; }

        [Required(ErrorMessage = "Customer ID is required for an order.")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Order items are required.")]
        [MinLength(1, ErrorMessage = "An order must have at least one item.")]
        public IList<CreateOrderItemDto> OrderItems { get; set; }
    }

}
