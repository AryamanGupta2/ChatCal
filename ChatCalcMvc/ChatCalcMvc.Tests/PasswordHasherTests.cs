using ChatCalcMvc.Repositories;
using Xunit;

public class PasswordHasherTests
{
    [Fact]
    public void HashAndVerify_Works()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.HashPassword("secret");
        Assert.True(hasher.Verify("secret", hash));
        Assert.False(hasher.Verify("wrong", hash));
    }
}
