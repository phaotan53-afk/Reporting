
using System.Text.Json.Serialization;

namespace Reporting.API.DTOs.Orders
{
    public class OrderResponseDto
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [JsonPropertyName("items")]
        public List<OrderItemResponseDto> Items { get; set; } = new();

        [JsonPropertyName("orderItems")]
        public List<OrderItemResponseDto> OrderItems { get; set; } = new();

        [JsonIgnore]
        public List<OrderItemResponseDto> AllItems =>
            OrderItems.Count > 0 ? OrderItems : Items;
    }

    public class OrderItemResponseDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
