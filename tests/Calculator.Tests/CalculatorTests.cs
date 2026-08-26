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
    public void Divide_returns_the_quotient()
    {
        Assert.Equal(4, _calculator.Divide(20, 5));
    }

    [Fact]
    public void Divide_throws_when_divisor_is_zero()
    {
        Assert.Throws<DivideByZeroException>(() => _calculator.Divide(10, 0));
    }
}
