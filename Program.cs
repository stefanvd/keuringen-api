var builder = WebApplication.CreateBuilder(args);

// Add services to the container (dependency injection).
builder.Services.AddOpenApi();

var app = builder.Build();

// Middleware pipeline: OpenAPI docs only in development.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// In-memory "database" — enough to learn the API shape without EF Core.
var keuringen = new List<Keuring>
{
    new() { Id = 1, Type = "Elektrische installatie", Locatie = "Berchem", Datum = DateOnly.Parse("2026-12-20"), Status = "Gepland" },
    new() { Id = 2, Type = "Hijs- en hefwerktuig", Locatie = "Antwerpen", Datum = DateOnly.Parse("2026-12-18"), Status = "Goedgekeurd" },
    new() { Id = 3, Type = "Branddetectie", Locatie = "Gent", Datum = DateOnly.Parse("2026-12-22"), Status = "Gepland" },
};

var api = app.MapGroup("/keuringen");

// GET /keuringen — list all inspections
api.MapGet("/", () => Results.Ok(keuringen));

// GET /keuringen/1 — one inspection, or 404
api.MapGet("/{id:int}", (int id) =>
    keuringen.FirstOrDefault(k => k.Id == id) is { } k
        ? Results.Ok(k)
        : Results.NotFound());

// POST /keuringen — create, returns 201 Created with Location header
api.MapPost("/", (Keuring k) =>
{
    k.Id = keuringen.Max(x => x.Id) + 1;
    keuringen.Add(k);
    return Results.Created($"/keuringen/{k.Id}", k);
});

// PUT /keuringen/1 — full update
api.MapPut("/{id:int}", (int id, Keuring updated) =>
{
    var index = keuringen.FindIndex(k => k.Id == id);
    if (index < 0)
    {
        return Results.NotFound();
    }
    updated.Id = id;
    keuringen[index] = updated;
    return Results.Ok(updated);
});

// DELETE /keuringen/1 — returns 204 No Content
api.MapDelete("/{id:int}", (int id) =>
    keuringen.RemoveAll(k => k.Id == id) > 0
        ? Results.NoContent()
        : Results.NotFound());

app.Run();

public class Keuring
{
    public int Id { get; set; }
    public required string Type { get; set; }
    public required string Locatie { get; set; }
    public DateOnly Datum { get; set; }
    public required string Status { get; set; }
}
