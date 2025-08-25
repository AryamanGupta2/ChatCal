using ChatCalcMvc.Services;
using Xunit;

public class NumberToWordsServiceTests
{
    [Theory]
    [InlineData(0, "Zero")]
    [InlineData(6, "Six")]
    [InlineData(21, "Twenty One")]
    [InlineData(105, "One Hundred Five")]
    [InlineData(1234, "One Thousand Two Hundred Thirty Four")]
    public void ToWords_Ints(double num, string words)
    {
        var svc = new NumberToWordsService();
        Assert.Equal(words, svc.ToWords(num));
    }
}
