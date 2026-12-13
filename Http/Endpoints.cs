public static class Endpoints
{
    public static void MapRecords(this WebApplication app, IRecords entries)
    {
        var group = app.MapGroup("/revenue").RequireAuthorization();
        group.MapGet("/", () => entries.ToArray());
        group.MapGet("/{id:guid}", (Guid id) => entries.TryGetValue(id, out var value) ? Results.Ok(value) : Results.NotFound());
        group.MapPost("/", (Payment value) =>
        {
            if (!value.Valid()) return Results.BadRequest();
            var id = entries.Add(value);
            return Results.Created("/revenue/" + id, new { id, value });
        });
        group.MapPut("/{id:guid}", (Guid id, Payment value) =>
        {
            if (!value.Valid()) return Results.BadRequest();
            if (!entries.TryGetValue(id, out var old)) return Results.NotFound();
            return entries.TryUpdate(id, value, old) ? Results.NoContent() : Results.Conflict();
        });
        group.MapDelete("/{id:guid}", (Guid id) => entries.Remove(id) ? Results.NoContent() : Results.NotFound());
        group.MapGet("/report", (DateOnly from) =>
        {
            return Results.Text(WeeklyRevenue.Export(from,entries.Values), "text/csv");
        });
    }
}
