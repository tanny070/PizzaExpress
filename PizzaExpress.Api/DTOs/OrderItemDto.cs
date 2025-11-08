namespace PizzaExpress.Api.DTOs
{
    public class OrderItemDto
    {
        public int Id { get; set; }
        public int PizzaId { get; set; }
        public PizzaDto Pizza { get; set; }
        public int Quantity { get; set; }
    }
}
