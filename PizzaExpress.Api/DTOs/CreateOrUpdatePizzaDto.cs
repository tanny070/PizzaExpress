using System.ComponentModel.DataAnnotations;

namespace PizzaExpress.Api.DTOs
{
    public class CreateOrUpdatePizzaDto
    {
        [Required(ErrorMessage = "Pizza name is required.")]
        [MaxLength(255)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Ingredients { get; set; }

        [Required(ErrorMessage = "Pizza price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be a positive value.")]
        public decimal Price { get; set; }
    }
}
