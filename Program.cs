using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModelBindingMinimalAPI.Models.Dto;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add antiforgery for endpoints needing it (default)
builder.Services.AddAntiforgery();

var app = builder.Build();

// --- Required antiforgery middleware ---
app.UseAntiforgery();

// Enable Swagger at startup
app.UseSwagger();
app.UseSwaggerUI();

// ---------- OPEN SWAGGER BY DEFAULT ----------
app.MapGet("/", () => Results.Redirect("/swagger"));

// ---------------- ROUTE ----------------
app.MapGet("/products/{id}", (int id) =>
{
    return Results.Ok(new { Message = "Got product", Id = id });
});


// ---------------- QUERY ----------------
app.MapGet("/search", (string? term, int page = 1) =>
{
    return Results.Ok(new { term, page });
});


// ---------------- JSON BODY ----------------
app.MapPost("/products", (ProductDto product) =>
{
    return Results.Ok(new { Message = "Product added", Product = product });
});


// ---------------- FILE UPLOAD ----------------
// MUST ignore antiforgery for Swagger
app.MapPost("/upload",
    async ([FromForm] UploadDto model) =>
    {
        var path = Path.Combine("wwwroot/uploads");
        Directory.CreateDirectory(path);

        var filePath = Path.Combine(path, model.File.FileName);

        using var stream = File.Create(filePath);
        await model.File.CopyToAsync(stream);

        return Results.Ok(new { Message = "File uploaded", File = model.File.FileName });
    })
.DisableAntiforgery();   // <-- This is the CORRECT way in .NET 8/9// <-- FIX


// ---------------- MIXED BINDING ----------------
app.MapPost("/products/{id}/update",
    (int id, [FromQuery] bool notify, ProductDto body) =>
    {
        return Results.Ok(new { id, notify, body });
    });


// Auto-run Swagger UI
app.Run();



//| Feature | Endpoint |
//| ------------------- | ---------------------------------------- |
//| Route model binding | `/products/{id}`                         |
//| Query string        | `/search?term=`                          |
//| JSON body           | `POST /products`                         |
//| Form + File         | `POST /upload`                           |
//| Mixed binding       | `POST /products/{id}/ update ? notify = true` |
//| Validation | Data annotations applied to DTOs         |
//| Swagger support     | Auto UI for all endpoints                |
