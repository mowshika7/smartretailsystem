
namespace SmartRetail.API.Models
{
    public class CreateOrderRequest
    {
        public int CustomerId { get; set; }

        public List<CreateOrderItemRequest> Items { get; set; }
            = new List<CreateOrderItemRequest>();
    }

    public class CreateOrderItemRequest
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
