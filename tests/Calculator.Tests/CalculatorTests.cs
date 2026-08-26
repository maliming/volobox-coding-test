using Xunit;

namespace Calculator.Tests;

public class CalculatorTests
{
    private readonly Calculator _calculator = new();

    [Fact]
    public void Add_returns_the_sum()
    {
        Assert.Equal(5, _calculator.Add(2, 3));
    }

    [Fact]
    public void Subtract_returns_the_difference()
    {
        Assert.Equal(3, _calculator.Subtract(7, 4));
    }

    [Fact]
    public void Multiply_returns_the_product()
    {
        Assert.Equal(42, _calculator.Multiply(6, 7));
    }

    [Fact]
    public void Divide_throws_when_divisor_is_zero()
    {
        Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10, 0));
    }

    [Fact]
    public void Modulo_returns_the_remainder()
    {
        Assert.Equal(1, _calculator.Modulo(10, 3));
    }

    [Fact]
    public void Modulo_throws_when_divisor_is_zero()
    {
        Assert.Throws<DivideByZeroException>(() => _calculator.Modulo(10, 0));
    }
}
