namespace Task2;

// Task 2. Parameterized GET Tests
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();
        var products = Enumerable.Range(1, 100)
            .ToDictionary(id => id, id => new { id, name = $"Товар {id}" });

        app.MapGet("/products/{id:int}", (int id) =>
            products.TryGetValue(id, out var product)
                ? Results.Ok(product)
                : Results.NotFound());

        app.Run();
    }
}
