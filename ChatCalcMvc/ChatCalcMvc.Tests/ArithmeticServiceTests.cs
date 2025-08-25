using ChatCalcMvc.Services;
using Xunit;

public class ArithmeticServiceTests
{
    [Theory]
    [InlineData("2+4", 6)]
    [InlineData("2 + 4 * 5", 22)]
    [InlineData("(2 + 4) * 5", 30)]
    [InlineData("10/2 + 3", 8)]
    public void Evaluate_Works(string expr, double expected)
    {
        var svc = new ArithmeticService();
        var result = svc.Evaluate(expr);
        Assert.Equal(expected, result, 5);
    }
}
