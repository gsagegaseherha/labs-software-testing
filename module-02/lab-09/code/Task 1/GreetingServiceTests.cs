using NUnit.Framework;

namespace Task1;

[TestFixture]
[Category("Integration")]
public class GreetingServiceTests
{
    private StringWriter _output = null!;

    // 3. Using [SetUp] and [TearDown] to manage setup and cleanup.
    [SetUp]
    public void SetUp()
    {
        // Для кожного тесту створюємо окремий буфер виведення.
        _output = new StringWriter();
    }

    [TearDown]
    public void TearDown()
    {
        _output.Dispose();
    }

    // 2. Test that GreetingService and TimeService work together without mocks.
    [TestCase(4, 59, "Good night")]
    [TestCase(5, 0, "Good morning")]
    [TestCase(11, 59, "Good morning")]
    [TestCase(12, 0, "Good afternoon")]
    [TestCase(17, 59, "Good afternoon")]
    [TestCase(18, 0, "Good evening")]
    [TestCase(21, 59, "Good evening")]
    [TestCase(22, 0, "Good night")]
    public void Run_AtTimeOfDayBoundary_ShouldPrintCorrectGreeting(
        int hour, int minute, string expected)
    {
        // Arrange — задаємо час, щоб результат не залежав від години запуску тесту.
        var time = new TimeOnly(hour, minute);

        // Act — програма створює обидва сервіси та записує привітання в буфер.
        Program.Run(time, _output);

        // Assert — перевіряємо весь рядок до та після кожної зміни частини доби.
        Assert.That(_output.ToString(), Is.EqualTo(expected + Environment.NewLine));
    }
}
