namespace Calculator;

public class Calculator
{
    public int Add(int left, int right) => left + right;

    public int Subtract(int left, int right) => left - right;

    public int Multiply(int left, int right) => left * right;

    public int Divide(int dividend, int divisor)
    {
        if (divisor == 0)
        {
            throw new DivideByZeroException();
        }

        return dividend / divisor;
    }

    public int Modulo(int dividend, int divisor)
    {
        if (divisor == 0)
        {
            throw new DivideByZeroException();
        }

        return dividend % divisor;
    }
}
