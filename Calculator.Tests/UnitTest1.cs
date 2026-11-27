using Calculator;

namespace Calculator.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator = new();

    [Fact]
    public void Add_ShouldReturnCorrectSum()
    {
        // Arrange
        double a = 10;
        double b = 5;

        // Act
        double result = _calculator.Add(a, b);

        // Assert
        Assert.Equal(15, result);
    }

    [Fact]
    public void Add_ShouldHandleNegativeNumbers()
    {
        double result = _calculator.Add(-10, -5);

        Assert.Equal(-15, result);
    }

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(10, 20, 30)]
    [InlineData(-5, 10, 5)]
    public void Add_ShouldReturnCorrectResult(double a, double b, double expected)
    {
        double result = _calculator.Add(a, b);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Subtract_ShouldReturnCorrectDifference()
    {
        double result = _calculator.Subtract(10, 5);

        Assert.Equal(5, result);
    }

    [Fact]
    public void Subtract_ShouldHandleNegativeResult()
    {
        double result = _calculator.Subtract(5, 10);

        Assert.Equal(-5, result);
    }

    [Theory]
    [InlineData(2, 3, 6)]
    [InlineData(5, 5, 25)]
    [InlineData(-2, 3, -6)]
    public void Multiply_ShouldReturnCorrectResult(double a, double b, double expected)
    {
        double result = _calculator.Multiply(a, b);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Multiply_ByZero_ShouldReturnZero()
    {
        double result = _calculator.Multiply(100, 0);

        Assert.Equal(0, result);
    }
}