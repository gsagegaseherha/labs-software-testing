using System.Text.Json.Serialization;

namespace Task3;

// 1. Creating a model CreateOrderRequest for POST /orders.
public class CreateOrderRequest
{
    // Завдяки цьому атрибуту Without(o => o.CustomerId) прибирає поле з JSON.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CustomerId { get; set; }

    public decimal? TotalAmount { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}
