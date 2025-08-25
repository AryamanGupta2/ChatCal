using ChatCalcMvc.Services;
using Microsoft.Extensions.Options;
using Xunit;

public class TokenServiceTests
{
    [Fact]
    public void CreateAndValidate_Works()
    {
        var opts = Options.Create(new JwtOptions
        {
            Secret = "unit_test_secret_key_please_change",
            Issuer = "X",
            Audience = "Y",
            ExpiryMinutes = 5
        });
        var tokens = new TokenService(opts);
        var token = tokens.CreateToken(1, "alice");
        var principal = tokens.ValidateToken(token);
        Assert.NotNull(principal);
    }
}
