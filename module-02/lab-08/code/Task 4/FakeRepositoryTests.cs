using NUnit.Framework;

namespace Task4;

public class FakeRepositoryTests
{
    // 3. Test that items are stored and retrieved correctly
    [Test]
    public void GetAll_AfterAddingItems_ShouldReturnItemsInInsertionOrder()
    {
        // Arrange
        IRepository<string> repository = new FakeRepository<string>();

        // Act — додаємо також повторне значення
        repository.Add("Книга");
        repository.Add("Зошит");
        repository.Add("Книга");
        var items = repository.GetAll();

        // Assert — перевіряємо кількість, значення та порядок елементів
        Assert.That(items, Is.EqualTo(new[] { "Книга", "Зошит", "Книга" }));
    }

    [Test]
    public void GetAll_WhenRepositoryIsEmpty_ShouldReturnEmptyCollection()
    {
        // Arrange
        IRepository<int> repository = new FakeRepository<int>();

        // Act
        var items = repository.GetAll();

        // Assert
        Assert.That(items, Is.Empty);
    }
}
