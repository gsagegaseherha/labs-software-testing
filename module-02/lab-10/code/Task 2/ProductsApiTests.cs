using System.Net;
using AutoFixture;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;

namespace Task2;

[TestFixture]
[Category("API")]
public class ProductsApiTests
{
    private readonly WebApplicationFactory<Program> _factory = new();

    [OneTimeTearDown]
    public async Task TearDown() => await _factory.DisposeAsync();

    // 1. Use AutoFixture to generate a collection of product IDs in the given range.
    private static int[] GenerateProductIds(int min, int max)
    {
        var fixture = new Fixture();
        fixture.Customizations.Add(new RandomNumericSequenceGenerator(min, max));
        return fixture.CreateMany<int>(3).ToArray();
    }

    private static IEnumerable<TestCaseData> ProductCases()
    {
        // 2a. Для наявних товарів очікуємо 200 OK. Обидві межі перевіряємо завжди.
        yield return new TestCaseData(1, HttpStatusCode.OK);
        yield return new TestCaseData(100, HttpStatusCode.OK);

        // Назви випадкових тестів у Test Explorer залишаються сталими між запусками.
        var validIds = GenerateProductIds(2, 99);
        for (int i = 0; i < validIds.Length; i++)
        {
            yield return new TestCaseData(validIds[i], HttpStatusCode.OK)
                .SetName($"GetProduct_RandomValidId_Case{i + 1}_ShouldReturn200");
        }

        // 2b. Для ID > 1000 очікуємо 404 Not Found. Перший такий ID дорівнює 1001.
        yield return new TestCaseData(1001, HttpStatusCode.NotFound);
        var invalidIds = GenerateProductIds(1002, 10_000);
        for (int i = 0; i < invalidIds.Length; i++)
        {
            yield return new TestCaseData(invalidIds[i], HttpStatusCode.NotFound)
                .SetName($"GetProduct_RandomInvalidId_Case{i + 1}_ShouldReturn404");
        }
    }

    // 2. Use NUnit TestCaseSource to pass each ID and its expected status to the test.
    [TestCaseSource(nameof(ProductCases))]
    public async Task GetProduct_ById_ShouldReturnExpectedStatus(int id, HttpStatusCode expected)
    {
        // Arrange — підставляємо ID з поточного набору даних у шлях запиту.
        using var client = _factory.CreateClient();
        string path = $"/products/{id}";

        // Act — виконуємо GET і виводимо фактичний ID та статус у результат тесту.
        using var response = await client.GetAsync(path);
        TestContext.WriteLine($"GET {path} → {(int)response.StatusCode} {response.ReasonPhrase}");

        // Assert — порівнюємо відповідь API з очікуваним статусом для цього ID.
        Assert.That(response.StatusCode, Is.EqualTo(expected), $"GET {path}");
    }
}
