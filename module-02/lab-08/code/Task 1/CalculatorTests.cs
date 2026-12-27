using NUnit.Framework;

namespace Task1;

public class CalculatorTests
{
    [Test]
    public void Add_ShouldReturnCorrectSum()
    {
        // Arrange
        var calculator = new Calculator();
        int a = 2;
        int b = 3;

        // Act
        int result = calculator.Add(a, b);

        // Assert
        Assert.That(result, Is.EqualTo(5));
    }
}