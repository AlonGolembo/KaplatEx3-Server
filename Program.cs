using KaplatEx3_Server;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:8574");

builder.Services.AddSingleton<BookStore>();

builder.Services.ConfigureHttpJsonOptions(options => {
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

var app = builder.Build();

// --- ENDPOINTS ---

app.MapGet("/books/health", () => "OK"); // Health Check: Returns the string OK (not JSON)

app.MapPost("/book", (Book newBook, BookStore store) =>
{
    int resultId = store.AddBook(newBook);

    if (resultId == -1)
    {
        return Results.Conflict(new { errorMessage = $"Error: Book with the title [{newBook.title}] already exists in the system" });
    }

    if (resultId == -2)
    {
        return Results.Conflict(new { errorMessage = $"Error: Can’t create new Book that its year [{newBook.year}] is not in the accepted range [1940 -> 2100]" });
    }

    if (resultId == -3)
    {
        return Results.Conflict(new { errorMessage = $"Error: Can’t create new Book with negative price" });
    }

    return Results.Ok(new { result = resultId });
});

app.Run();