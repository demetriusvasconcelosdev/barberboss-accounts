using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication("Cookies").AddCookie();
builder.Services.AddAuthorization();
var app = builder.Build();
var entries = new ConcurrentDictionary<Guid, Entry>();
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
var group = app.MapGroup("/revenue").RequireAuthorization();
group.MapGet("/", () => entries.ToArray());
group.MapGet("/{id:guid}", (Guid id) => entries.TryGetValue(id, out var value) ? Results.Ok(value) : Results.NotFound());
group.MapPost("/", (Entry value) =>
{
    if (!value.Valid()) return Results.BadRequest();
    var id = Guid.NewGuid();
    entries[id] = value;
    return Results.Created("/revenue/" + id, new { id, value });
});
group.MapPut("/{id:guid}", (Guid id, Entry value) =>
{
    if (!value.Valid()) return Results.BadRequest();
    if (!entries.TryGetValue(id, out var old)) return Results.NotFound();
    return entries.TryUpdate(id, value, old) ? Results.NoContent() : Results.Conflict();
});
group.MapDelete("/{id:guid}", (Guid id) => entries.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());
group.MapGet("/report", (DateOnly from) =>
{
    var days = Enumerable.Range(0,7).Select(offset => from.AddDays(offset));
    var rows = days.Select(day => new { day, total = entries.Values.Where(v => v.Date == day).Sum(v => v.Amount) }).ToList();
    var csv = "day,total\n" + string.Join("\n", rows.Select(r => FormattableString.Invariant($"{r.day:yyyy-MM-dd},{r.total}")));
    return Results.Text(csv + FormattableString.Invariant($"\nWeek,{rows.Sum(r => r.total)}\n"), "text/csv");
});
app.Run();
record Credentials(string Login, string Password);
