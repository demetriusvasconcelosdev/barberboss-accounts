using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication("Cookies").AddCookie();
builder.Services.AddAuthorization();
builder.Services.AddSingleton<IRecords, MemoryRecords>();
var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
var users = new ConcurrentDictionary<string, string>();
var hasher = new PasswordHasher<string>();
app.MapPost("/register", (Credentials c) =>
{
    if (string.IsNullOrWhiteSpace(c.Login) || c.Password is not { Length: >= 10 }) return Results.BadRequest();
    return users.TryAdd(c.Login, hasher.HashPassword(c.Login, c.Password)) ? Results.Ok() : Results.Conflict();
});
app.MapPost("/login", async (Credentials c, HttpContext http) =>
{
    if (!users.TryGetValue(c.Login, out var hash) || hasher.VerifyHashedPassword(c.Login, hash, c.Password) == PasswordVerificationResult.Failed)
        return Results.Unauthorized();
    var identity = new ClaimsIdentity(new [] { new Claim(ClaimTypes.Name, c.Login) }, "Cookies");
    await http.SignInAsync(new ClaimsPrincipal(identity));
    return Results.Ok();
});
app.MapPost("/logout", async (HttpContext http) => await http.SignOutAsync());
app.MapRecords(app.Services.GetRequiredService<IRecords>());
app.Run();
record Credentials(string Login, string Password);
