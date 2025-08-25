using ChatCalcMvc.Middleware;
using ChatCalcMvc.Models;
using ChatCalcMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatCalcMvc.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _auth;
    private readonly ITokenService _tokens;

    public AccountController(IAuthService auth, ITokenService tokens)
    {
        _auth = auth; _tokens = tokens;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
        {
            ViewBag.Error = "Please enter username and password.";
            return View();
        }

        var user = await _auth.ValidateUserAsync(req.Username.Trim(), req.Password);
        if (user == null)
        {
            ViewBag.Error = "Invalid credentials.";
            return View();
        }

        var token = _tokens.CreateToken(user.Id, user.Username);
        JwtCookieAuthMiddleware.SetAuthCookie(Response, token);
        return RedirectToAction("Index", "Chat");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        JwtCookieAuthMiddleware.ClearAuthCookie(Response);
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult ChangePassword() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest req)
    {
        try
        {
            if (User?.Identity?.IsAuthenticated != true) return RedirectToAction("Login");
            int userId = int.Parse(User.Claims.First(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            await _auth.ChangePasswordAsync(userId, req.CurrentPassword, req.NewPassword);
            ViewBag.Success = "Password updated successfully.";
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
        }
        return View();
    }
}
