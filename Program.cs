using KaplatEx3_Server;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:8574");

builder.Services.AddSingleton<BookStore>();

builder.Services.ConfigureHttpJsonOptions(options => {
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

var app = builder.Build();

// --- ENDPOINTS ---

// Health end point
app.MapGet("/books/health", () => "OK"); // Health Check: Returns the string OK (not JSON)

// Create new book endpoint (POST)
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

// GET total books endpoint
app.MapGet("/books/total", (
    [FromQuery(Name = "author")] string? author,
    [FromQuery(Name = "price-bigger-than")] int? pbt,
    [FromQuery(Name = "price-less-than")] int? plt,
    [FromQuery(Name = "year-bigger-than")] int? ybt,
    [FromQuery(Name = "year-less-than")] int? ylt,
    [FromQuery(Name = "genres")] string? genres,
    BookStore store) =>
{
    var parsedGenres = Utils.ParseGenres(genres);

    if (parsedGenres == null && !string.IsNullOrEmpty(genres))
    {
        return Results.BadRequest(new { errorMessage = "Invalid genre provided" });
    }

    // 2. Get the filtered count from your BookStore logic
    List<Book> filteredBooks = store.GetFilteredBooks(author, pbt, plt, ybt, ylt, parsedGenres);
    int filteredBooksCount = filteredBooks.Count();

    // 3. Return the count in the required result envelope
    return Results.Ok(new { result = filteredBooksCount });
});

// GET books data endpoint
app.MapGet("/books", (
    [FromQuery(Name = "author")] string? author,
    [FromQuery(Name = "price-bigger-than")] int? pbt,
    [FromQuery(Name = "price-less-than")] int? plt,
    [FromQuery(Name = "year-bigger-than")] int? ybt,
    [FromQuery(Name = "year-less-than")] int? ylt,
    [FromQuery(Name = "genres")] string? genres,
    BookStore store) =>
{
    var parsedGenres = Utils.ParseGenres(genres);

    if (parsedGenres == null && !string.IsNullOrEmpty(genres))
    {
        return Results.BadRequest(new { errorMessage = "Invalid genre provided" });
    }

    // 2. Get the filtered count from your BookStore logic
    List<Book> filteredBooks = store.GetFilteredBooks(author, pbt, plt, ybt, ylt, parsedGenres);
    //int filteredBooksCount = filteredBokks.Count();

    // 3. Return the count in the required result envelope
    return Results.Ok(new { result = filteredBooks });
});

// GET single book data endpoint
app.MapGet("/book", (int id, BookStore store) =>
{
    var book = store.GetBookById(id);

    // In case the book id doesn't exist
    if (book == null)
    {
        return Results.NotFound(new { errorMessage = $"Error: no such Book with id {id}" });
    }

    // Success: Returns the book object directly as JSON
    return Results.Ok(new { result = book });
});

app.MapPut("/book", (int id, int price, BookStore store) =>
{
    int oldPrice = store.UpdateBookPrice(id, price);

    if (oldPrice == -1)
    {
        return Results.NotFound(new { errorMessage = $"Error: no such Book with id {id}" });
    }

    if (oldPrice == -2)
    {
        return Results.Conflict(new { errorMessage = $"Error: price update for Book {id} must be a positive integer" });
    }

    return Results.Ok(new { result = oldPrice });
});

app.MapDelete("/book", (int id, BookStore store) =>
{
    int remainingCount = store.DeleteBookFromInventory(id);

    if (remainingCount == -1)
    {
        return Results.NotFound(new { errorMessage = $"Error: no such book with id {id}" });
    }

    return Results.Ok(new { result = remainingCount });
});

app.Run();