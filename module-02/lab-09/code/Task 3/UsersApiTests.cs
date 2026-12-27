using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NUnit.Framework;

namespace Task3;

[TestFixture]
[Category("Integration")]
public class UsersApiTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private AppDbContext _db = null!;
    private bool _databaseCreated;

    // 2. Use WebApplicationFactory<Program> to test the API.
    private class TestApiFactory(string connectionString) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Замінюємо лише підключення. Контролер, сервіс і репозиторій залишаються справжніми.
            builder.UseSetting("ConnectionStrings:Users", connectionString);
        }
    }

    [SetUp]
    public async Task SetUp()
    {
        // Кожен тест працює у власній базі PostgreSQL окремо від звичайного запуску API.
        var connection = new NpgsqlConnectionStringBuilder
        {
            Host = "127.0.0.1",
            Port = 5432,
            Username = "postgres",
            Database = $"lab9_task3_test_{Guid.NewGuid():N}",
            Pooling = false
        };

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connection.ConnectionString)
            .Options;
        _db = new AppDbContext(options);
        _databaseCreated = await _db.Database.EnsureCreatedAsync();
        _factory = new TestApiFactory(connection.ConnectionString);
    }

    [TearDown]
    public async Task TearDown()
    {
        await _factory.DisposeAsync();
        if (_databaseCreated)
        {
            await _db.Database.EnsureDeletedAsync();
        }
        await _db.DisposeAsync();
    }

    [Test]
    public async Task PostThenGet_ShouldReturnUserAndPersistDataInPostgreSql()
    {
        // Arrange — пробіли в імені дають змогу перевірити обробку даних у UserService.
        using var client = _factory.CreateClient();
        var request = new CreateUserRequest { Name = "  Софія  ", Email = "sofia@example.com" };

        // 2a. Act — send a POST /api/users request to add a user.
        using var post = await client.PostAsJsonAsync("/api/users", request);

        // Assert — перевіряємо статус 201, згенерований Id та поля відповіді.
        Assert.That(post.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        var created = await post.Content.ReadFromJsonAsync<User>();
        Assert.That(created, Is.Not.Null);
        Assert.That(created!.Id, Is.Positive);
        Assert.That(created.Name, Is.EqualTo("Софія"));
        Assert.That(created.Email, Is.EqualTo(request.Email));

        // 2b. Act — send a GET /api/users request to retrieve the user.
        using var get = await client.GetAsync("/api/users");

        // Assert — перевіряємо статус 200 та збіг усіх полів з відповіддю POST.
        Assert.That(get.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var users = await get.Content.ReadFromJsonAsync<List<User>>();
        Assert.That(users, Has.Count.EqualTo(1));
        Assert.That(users![0], Is.EqualTo(created).UsingPropertiesComparer());

        // Окремим контекстом читаємо запис прямо з БД, оминаючи HTTP та репозиторій.
        var saved = await _db.Users.AsNoTracking().SingleAsync();
        Assert.That(saved, Is.EqualTo(created).UsingPropertiesComparer());
    }

    [Test]
    public async Task Post_WithInvalidEmail_ShouldReturnBadRequestAndKeepDatabaseEmpty()
    {
        // Arrange — надсилаємо некоректну електронну адресу.
        using var client = _factory.CreateClient();
        var request = new CreateUserRequest { Name = "Тарас", Email = "invalid" };

        // Act
        using var post = await client.PostAsJsonAsync("/api/users", request);

        // Assert — API відхиляє запит зі статусом 400, а таблиця залишається порожньою.
        Assert.That(post.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(await _db.Users.AnyAsync(), Is.False);
    }
}
