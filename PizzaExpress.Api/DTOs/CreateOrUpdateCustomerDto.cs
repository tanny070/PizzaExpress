using System.ComponentModel.DataAnnotations;

namespace PizzaExpress.Api.DTOs
{
    public class CreateOrUpdateCustomerDto
    {
        [Required(ErrorMessage = "Customer name is required.")]
        [MaxLength(255)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Address { get; set; }

        [MaxLength(50)]
        public string Phone { get; set; }
    }
}
