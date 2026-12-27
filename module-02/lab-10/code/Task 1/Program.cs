using System.Collections.Concurrent;

namespace Task1;

// Task 1. Basic API Test
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        // Перед виконанням POST перевіряємо атрибути Required та EmailAddress.
        builder.Services.AddValidation();
        var app = builder.Build();
        var users = new ConcurrentDictionary<Guid, CreateUserRequest>();

        app.MapPost("/users", (CreateUserRequest request) =>
        {
            var userId = Guid.NewGuid();
            users[userId] = request;
            return Results.Created($"/users/{userId}", new { userId });
        });

        app.Run();
    }
}
