using System;
using NUnit.Framework;

namespace Task2;

public class CalculatorTests
{
    // Завдання 1. Перевірка правильності додавання
    [Test]
    public void Add_ShouldReturnCorrectSum()
    {
        // Arrange — створення калькулятора та підготовка чисел
        var calculator = new Calculator();
        int a = 2;
        int b = 3;

        // Act — виконання додавання
        int result = calculator.Add(a, b);

        // Assert — перевірка, що сума дорівнює 5
        Assert.That(result, Is.EqualTo(5));
    }

    // Завдання 2
    // a. Valid division — перевірка правильності ділення
    [Test]
    public void Divide_ShouldReturnCorrectQuotient()
    {
        // Arrange — створення об'єкта калькулятора
        var calculator = new Calculator();

        // Act — ділення числа 12 на 3
        int result = calculator.Divide(12, 3);

        // Assert — перевірка, що результат дорівнює 4
        Assert.That(result, Is.EqualTo(4));
    }

    // b. Division by zero — перевірка винятку при діленні на нуль
    [Test]
    public void Divide_ByZero_ShouldThrowDivideByZeroException()
    {
        // Arrange — створення об'єкта калькулятора
        var calculator = new Calculator();

        // Act — готуємо виклик, який виконає Assert.Throws
        void DivideByZero() => calculator.Divide(12, 0);

        // Assert — виконання операції та перевірка виникнення
        // винятку DivideByZeroException
        Assert.Throws<DivideByZeroException>(DivideByZero);
    }

    // c. Negative inputs — перевірка ділення від'ємних чисел
    [TestCase(-12, 3, -4)]  // Від'ємне число ділимо на додатне
    [TestCase(12, -3, -4)]  // Додатне число ділимо на від'ємне
    [TestCase(-12, -3, 4)]  // Від'ємне число ділимо на від'ємне
    public void Divide_WithNegativeInputs_ShouldReturnCorrectQuotient(
        int a, int b, int expected)
    {
        // Arrange — створення об'єкта калькулятора
        var calculator = new Calculator();

        // Act — виконання ділення для кожного набору параметрів
        int result = calculator.Divide(a, b);

        // Assert — порівняння отриманого результату з очікуваним
        Assert.That(result, Is.EqualTo(expected));
    }
}