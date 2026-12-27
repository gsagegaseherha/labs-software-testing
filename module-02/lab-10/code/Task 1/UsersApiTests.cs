using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AutoFixture;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;

namespace Task1;

[TestFixture]
[Category("API")]
public class UsersApiTests
{
    // Фабрика запускає API з Program.cs у процесі тестів.
    private readonly WebApplicationFactory<Program> _factory = new();

    [OneTimeTearDown]
    public async Task TearDown() => await _factory.DisposeAsync();

    // 2. Implement a test for POST /users with random valid data.
    [Test]
    public async Task CreateUser_WithRandomValidData_ShouldReturn201AndUserId()
    {
        // 3. Arrange — AutoFixture генерує дані, а для Email задаємо коректний формат.
        using var client = _factory.CreateClient();
        var fixture = new Fixture();
        var request = fixture.Build<CreateUserRequest>()
            .With(u => u.Email, $"user_{Guid.NewGuid():N}@test.com")
            .With(u => u.Age, Random.Shared.Next(18, 81))
            .Create();

        // 4. Act — надсилаємо модель у тілі запиту з Content-Type application/json.
        using var response = await client.PostAsJsonAsync("/users", request);

        // 5. Assert — перевіряємо статус 201 Created і непорожнє поле userId у JSON.
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.That(body.TryGetProperty("userId", out var userId), Is.True);
        Assert.That(userId.GetString()?.Trim(), Is.Not.Null.And.Not.Empty);
        TestContext.WriteLine($"POST /users → {(int)response.StatusCode} {response.ReasonPhrase}, userId = {userId}");
    }

    // Додаткова перевірка до п. 1 — користувача можна створити без age.
    [Test]
    public async Task CreateUser_WithoutAge_ShouldReturn201()
    {
        // Arrange — заповнюємо лише обов'язкові поля.
        using var client = _factory.CreateClient();
        var request = new CreateUserRequest
        {
            FirstName = "Ірина",
            LastName = "Коваль",
            Email = "iryna@test.com"
        };

        // Act
        using var response = await client.PostAsJsonAsync("/users", request);

        // Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
    }

    // Перевіряємо п'ять некоректних запитів до POST /users.
    [TestCase(null, "Коваль", "iryna@test.com")]
    [TestCase("   ", "Коваль", "iryna@test.com")]
    [TestCase("Ірина", "", "iryna@test.com")]
    [TestCase("Ірина", "Коваль", null)]
    [TestCase("Ірина", "Коваль", "iryna.test.com")]
    public async Task CreateUser_WithInvalidData_ShouldReturn400(
        string? firstName, string? lastName, string? email)
    {
        // Arrange — у кожному випадку порушуємо лише одну вимогу до полів.
        using var client = _factory.CreateClient();
        var request = new { firstName, lastName, email };

        // Act
        using var response = await client.PostAsJsonAsync("/users", request);

        // Assert — API відхиляє запит зі статусом 400 Bad Request.
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
}
