using System.Collections.Concurrent;

namespace Task3;

// Task 3. Negative API Test 
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();
        var orders = new ConcurrentDictionary<Guid, CreateOrderRequest>();

        app.MapPost("/orders", (CreateOrderRequest request) =>
        {
            // Збираємо всі порушення, щоб клієнт отримав їх в одній відповіді.
            var details = new List<string>();
            if (string.IsNullOrWhiteSpace(request.CustomerId))
                details.Add("CustomerId is required");

            if (request.TotalAmount is null or <= 0)
                details.Add("TotalAmount must be greater than 0");

            if (request.Items is null || request.Items.Count == 0)
                details.Add("Items must contain at least one item");

            if (details.Count > 0)
                return Results.BadRequest(new { error = "Validation failed", details });

            var orderId = Guid.NewGuid();
            orders[orderId] = request;
            return Results.Created($"/orders/{orderId}", new { orderId });
        });

        app.Run();
    }
}
