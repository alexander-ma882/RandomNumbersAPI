using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore; // 👈 agregado para Scalar

var builder = WebApplication.CreateBuilder(args);

// 👇 agregar servicios de Swagger/Scalar
builder.Services.AddOpenApi();

var app = builder.Build();

// 👇 activar Swagger + Scalar UI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "Random Number API";
        options.Theme = ScalarTheme.Mars; // podés cambiar el tema si querés
    });
}

app.MapGet("/random/number", ([FromQuery] int? min, [FromQuery] int? max) =>
{
    var rng = new Random();

    if (min.HasValue && max.HasValue)
    {
        if (min > max)
            return Results.BadRequest(new { error = "min no puede ser mayor que max" });

        return Results.Ok(new { result = rng.Next(min.Value, max.Value + 1) });
    }

    return Results.Ok(new { result = rng.Next(0, 100) }); // por defecto 0-99
});

app.MapGet("/random/decimal", () =>
{
    var rng = new Random();
    return Results.Ok(new { result = rng.NextDouble() }); // 0-1
});

app.MapGet("/random/string", ([FromQuery] int length) =>
{
    if (length <= 0) length = 8;
    if (length < 1 || length > 1024)
        return Results.BadRequest(new { error = "length debe estar entre 1 y 1024" });

    const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    var rng = new Random();
    var result = new string(Enumerable.Repeat(chars, length)
        .Select(s => s[rng.Next(s.Length)]).ToArray());

    return Results.Ok(new { result });
});

app.MapPost("/random/custom", ([FromBody] CustomRequest req) =>
{
    var rng = new Random();

    if (req.Type == "number")
    {
        if (req.Min == null || req.Max == null)
            return Results.BadRequest(new { error = "Debe enviar min y max" });
        if (req.Min > req.Max)
            return Results.BadRequest(new { error = "min no puede ser mayor que max" });

        return Results.Ok(new { result = rng.Next(req.Min.Value, req.Max.Value + 1) });
    }
    else if (req.Type == "decimal")
    {
        int decimals = req.Decimals ?? 2;
        var num = rng.NextDouble();
        var result = Math.Round(num, decimals);
        return Results.Ok(new { result });
    }
    else if (req.Type == "string")
    {
        int length = req.Length ?? 8;
        if (length < 1 || length > 1024)
            return Results.BadRequest(new { error = "length debe estar entre 1 y 1024" });

        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var result = new string(Enumerable.Repeat(chars, length)
            .Select(s => s[rng.Next(s.Length)]).ToArray());
        return Results.Ok(new { result });
    }
    else
    {
        return Results.BadRequest(new { error = "type inválido (usar: number, decimal, string)" });
    }
});

app.Run();

public class CustomRequest
{
    public string? Type { get; set; }
    public int? Min { get; set; }
    public int? Max { get; set; }
    public int? Decimals { get; set; }
    public int? Length { get; set; }
}