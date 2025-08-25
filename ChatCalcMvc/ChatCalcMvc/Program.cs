using ChatCalcMvc.Data;
using ChatCalcMvc.Middleware;
using ChatCalcMvc.Repositories;
using ChatCalcMvc.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Options
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

// DI - Data
builder.Services.AddSingleton<IConnectionFactory>(sp =>
    new SqliteConnectionFactory(Path.Combine(AppContext.BaseDirectory, "app.db")));
builder.Services.AddSingleton<DbInitializer>();

// DI - Repos
builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IActivityRepository, ActivityRepository>();

// DI - Services
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<IAuthService, AuthService>();
builder.Services.AddSingleton<IArithmeticService, ArithmeticService>();
builder.Services.AddSingleton<INumberToWordsService, NumberToWordsService>();
builder.Services.AddSingleton<IActivityService, ActivityService>();

var app = builder.Build();

// Ensure DB + seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DbInitializer>();
    await db.EnsureCreatedAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Custom JWT cookie auth -> sets HttpContext.User
app.UseMiddleware<JwtCookieAuthMiddleware>();

// Simple gate to redirect unauthenticated users away from protected pages
app.Use(async (ctx, next) =>
{
    var path = ctx.Request.Path.Value?.ToLowerInvariant() ?? "";

    bool isPublic =
        path.StartsWith("/account/login") ||
        path.StartsWith("/account/logout") ||
        path.StartsWith("/css/") ||
        path.StartsWith("/js/") ||
        path.StartsWith("/favicon");

    if (!isPublic && (ctx.User?.Identity?.IsAuthenticated != true))
    {
        ctx.Response.Redirect("/Account/Login");
        return;
    }

    await next();
});


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Chat}/{action=Index}/{id?}");

app.Run();
