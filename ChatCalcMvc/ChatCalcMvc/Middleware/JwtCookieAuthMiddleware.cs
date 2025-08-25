using System.Security.Claims;
using ChatCalcMvc.Services;

namespace ChatCalcMvc.Middleware;

public class JwtCookieAuthMiddleware
{
    private readonly RequestDelegate _next;
    private const string CookieName = "app_auth";

    public JwtCookieAuthMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, ITokenService tokens)
    {
        if (context.User?.Identity?.IsAuthenticated == true)
        {
            await _next(context);
            return;
        }

        if (context.Request.Cookies.TryGetValue(CookieName, out var token) && !string.IsNullOrWhiteSpace(token))
        {
            var principal = tokens.ValidateToken(token);
            if (principal != null)
            {
                var id = new ClaimsIdentity(principal.Claims, authenticationType: "Jwt");
                context.User = new ClaimsPrincipal(id);
            }
        }

        await _next(context);
    }

    public static void SetAuthCookie(HttpResponse response, string token)
    {
        response.Cookies.Append(CookieName, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddHours(12)
        });
    }

    public static void ClearAuthCookie(HttpResponse response)
    {
        response.Cookies.Delete(CookieName);
    }
}
