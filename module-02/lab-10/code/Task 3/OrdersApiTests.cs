using System.Net;
using System.Net.Http.Json;
using AutoFixture;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;

namespace Task3;

[TestFixture]
[Category("API")]
public class OrdersApiTests
{
    private readonly WebApplicationFactory<Program> _factory = new();
    private record ValidationError(string Error, string[] Details);

    [OneTimeTearDown]
    public async Task TearDown() => await _factory.DisposeAsync();

    // 2. Implementing a negative test for POST /orders with an invalid payload.
    [Test]
    public async Task CreateOrder_WithInvalidPayload_ShouldReturn400AndValidationErrors()
    {
        // 3. Arrange — за допомогою AutoFixture порушуємо три правила в одному запиті.
        using var client = _factory.CreateClient();
        var fixture = new Fixture();
        var request = fixture.Build<CreateOrderRequest>()
            .With(o => o.TotalAmount, 0)               // 3a. Задаємо нульову суму.
            .Without(o => o.CustomerId)                // 3b. Пропускаємо обов'язкове поле.
            .With(o => o.Items, new List<OrderItem>()) // 3c. Залишаємо масив порожнім.
            .Create();

        // 4. Act — надсилаємо некоректне замовлення як JSON через POST /orders.
        using var response = await client.PostAsJsonAsync("/orders", request);

        // 5a. Assert — перевіряємо статус 400 Bad Request.
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        // 5b. Перевіряємо повідомлення в полі error.
        var body = await response.Content.ReadFromJsonAsync<ValidationError>();
        Assert.That(body, Is.Not.Null);
        Assert.That(body!.Error, Does.Contain("Validation failed"));

        // 5c. Перевіряємо згадки обох полів у details незалежно від порядку помилок.
        Assert.That(body.Details, Has.Some.Contains("CustomerId"));
        Assert.That(body.Details, Has.Some.Contains("TotalAmount"));
        TestContext.WriteLine($"POST /orders → {(int)response.StatusCode} {response.ReasonPhrase}, {body.Error}");
        foreach (var detail in body.Details)
            TestContext.WriteLine(detail);
    }

    // Додаткова перевірка до п. 3c — ізолюємо помилку порожнього масиву items.
    [Test]
    public async Task CreateOrder_WithEmptyItems_ShouldReturnOnlyItemsError()
    {
        // Arrange — клієнт і сума коректні, у замовленні немає товарів.
        using var client = _factory.CreateClient();
        var request = new CreateOrderRequest { CustomerId = "C-10", TotalAmount = 125m };

        // Act
        using var response = await client.PostAsJsonAsync("/orders", request);

        // Assert — API має вказати лише на поле Items.
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        var body = await response.Content.ReadFromJsonAsync<ValidationError>();
        Assert.That(body, Is.Not.Null);
        Assert.That(body!.Details, Has.Length.EqualTo(1));
        Assert.That(body.Details[0], Does.Contain("Items"));
    }

    // Перевіряємо також успішне створення замовлення.
    [Test]
    public async Task CreateOrder_WithValidPayload_ShouldReturn201()
    {
        // Arrange — передаємо клієнта, додатну суму та одну позицію.
        using var client = _factory.CreateClient();
        var request = new CreateOrderRequest
        {
            CustomerId = "C-10",
            TotalAmount = 125m,
            Items = new List<OrderItem> { new OrderItem { ProductId = 1, Quantity = 1 } }
        };

        // Act
        using var response = await client.PostAsJsonAsync("/orders", request);

        // Assert — коректний запит проходить усі три перевірки.
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
    }
}
