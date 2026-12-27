using Microsoft.EntityFrameworkCore;
using Npgsql;
using NUnit.Framework;

namespace Task2;

[TestFixture]
[Category("Integration")]
public class UserRepositoryTests
{
    private AppDbContext _db = null!;
    private UserRepository _repository = null!;
    private bool _databaseCreated;

    // 4. Use [OneTimeSetUp] to initialize the DB connection.
    [OneTimeSetUp]
    public async Task OpenDatabase()
    {
        var connection = new NpgsqlConnectionStringBuilder
        {
            Host = "127.0.0.1",
            Port = 5432,
            Username = "postgres",
            Database = $"lab9_task2_test_{Guid.NewGuid():N}",
            Pooling = false
        };
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connection.ConnectionString)
            .Options;

        _db = new AppDbContext(options);
        _databaseCreated = await _db.Database.EnsureCreatedAsync();
        await _db.Database.OpenConnectionAsync();
        _repository = new UserRepository(_db);
    }

    [SetUp]
    public async Task BeginTest()
    {
        await _db.Database.BeginTransactionAsync();
    }

    [TearDown]
    public async Task RollBackTest()
    {
        // Відкочуємо записи й очищаємо стан EF Core перед наступним тестом.
        await _db.Database.RollbackTransactionAsync();
        _db.ChangeTracker.Clear();
    }

    [OneTimeTearDown]
    public async Task CloseDatabase()
    {
        await _db.Database.CloseConnectionAsync();
        if (_databaseCreated)
        {
            // Видаляємо лише тимчасову базу, створену цим набором тестів.
            await _db.Database.EnsureDeletedAsync();
        }
        await _db.DisposeAsync();
    }

    // 3a. Insert a user into the database.
    [Test]
    public async Task AddUserAsync_ShouldSaveUserAndGenerateId()
    {
        // Arrange — новий користувач ще не має ідентифікатора.
        var user = new User { Name = "Олена", Email = "olena@example.com" };

        // Act — зберігаємо запис через репозиторій.
        await _repository.AddUserAsync(user);

        // Assert — незалежним запитом до таблиці перевіряємо Id та обидва поля.
        Assert.That(user.Id, Is.Positive);
        var saved = await _db.Users.AsNoTracking().SingleAsync(u => u.Id == user.Id);
        Assert.That(saved.Name, Is.EqualTo(user.Name));
        Assert.That(saved.Email, Is.EqualTo(user.Email));
    }

    // 3b. Retrieve the same user.
    [Test]
    public async Task GetUserByIdAsync_WithTwoUsers_ShouldReturnRequestedUser()
    {
        // Arrange — додаємо двох людей з однаковим ім'ям, але різними адресами.
        var first = new User { Name = "Іван", Email = "ivan1@example.com" };
        var second = new User { Name = "Іван", Email = "ivan2@example.com" };
        await _repository.AddUserAsync(first);
        await _repository.AddUserAsync(second);

        // Act — шукаємо саме другого користувача за його Id.
        var found = await _repository.GetUserByIdAsync(second.Id);

        // Assert — звіряємо всі поля з даними другого запису.
        Assert.That(found, Is.Not.Null);
        Assert.That(found!.Id, Is.EqualTo(second.Id));
        Assert.That(found.Name, Is.EqualTo(second.Name));
        Assert.That(found.Email, Is.EqualTo(second.Email));
    }

    // 3c. Delete the user and verify it is gone.
    [Test]
    public async Task DeleteUserAsync_ShouldRemoveOnlyRequestedUser()
    {
        // Arrange — спочатку переконуємося, що запис існує в БД.
        var removed = new User { Name = "Марія", Email = "maria@example.com" };
        var kept = new User { Name = "Андрій", Email = "andrii@example.com" };
        await _repository.AddUserAsync(removed);
        await _repository.AddUserAsync(kept);
        Assert.That(await _repository.GetUserByIdAsync(removed.Id), Is.Not.Null);

        // Act — видаляємо першого користувача за Id.
        await _repository.DeleteUserAsync(removed.Id);

        // Assert — повторний пошук повертає null, а інший запис залишився в таблиці.
        Assert.That(await _repository.GetUserByIdAsync(removed.Id), Is.Null);
        Assert.That(await _db.Users.AnyAsync(u => u.Id == kept.Id), Is.True);
    }
}
