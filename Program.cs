using KaplatEx3_Server;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();

LogManager.Initialize();

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(8574);
});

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
    int reqNum = LogManager.IncrementRequestCounter();
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
    string reqInfo = LogManager.FormatLogLine("INFO", $"Incoming request | #{reqNum} | resource: /book | HTTP Verb POST", reqNum);
    LogManager.RequestLogger.Information(reqInfo);

    try
    {
        int bookNumberBefore = store.GetTotalBookCount();
        int assignedId = store.GetNextId();
        
        int resultId = store.AddBook(newBook);

        if (resultId == -1)
        {
            string errorText = $"Error: Book with the title [{newBook.title}] already exists in the system";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog); // Log to books-logger at ERROR level

            return Results.Conflict(new { errorMessage = $"Error: Book with the title [{newBook.title}] already exists in the system" });
        }

        if (resultId == -2)
        {
            string errorText = $"Error: Can’t create new Book that its year [{newBook.year}] is not in the accepted range [1940 -> 2100]";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog);

            return Results.Conflict(new { errorMessage = $"Error: Can’t create new Book that its year [{newBook.year}] is not in the accepted range [1940 -> 2100]" });
        }

        if (resultId == -3)
        {
            string errorText = $"Error: Can’t create new Book with negative price";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog);

            return Results.Conflict(new { errorMessage = $"Error: Can’t create new Book with negative price" });
        }

        string bookInfo = LogManager.FormatLogLine("INFO", $"Creating new Book with Title [{newBook.title}]", reqNum);
        LogManager.BooksLogger.Information(bookInfo);

        string bookDebug = LogManager.FormatLogLine("DEBUG", $"Currently there are {bookNumberBefore} Books in the system. New Book will be assigned with id {assignedId}", reqNum);
        LogManager.BooksLogger.Debug(bookDebug);

        return Results.Ok(new { result = resultId });
    }
    finally
    {
        stopwatch.Stop();
        string reqDebug = LogManager.FormatLogLine("DEBUG", $"request #{reqNum} duration: {stopwatch.ElapsedMilliseconds}ms", reqNum);
        LogManager.RequestLogger.Debug(reqDebug);
    }
    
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

// GET /logs/level
app.MapGet("/logs/level", (string loggerName) =>
{
    if (loggerName == "request-logger")
    {
        return Results.Ok(LogManager.RequestLevelSwitch.MinimumLevel.ToString().ToUpper());
    }
    if (loggerName == "books-logger")
    {
        return Results.Ok(LogManager.BooksLevelSwitch.MinimumLevel.ToString().ToUpper());
    }

    // Return 400 Bad Request if the logger name is invalid
    return Results.Text("Invalid logger-name. Choose 'request-logger' or 'books-logger'.", statusCode: 400);
});

// PUT /logs/level
app.MapPut("/logs/level", (string loggerName, string loggerLevel) =>
{
    // Validate and parse the incoming level string
    if (!Enum.TryParse<Serilog.Events.LogEventLevel>(loggerLevel, true, out var parsedLevel))
    {
        return Results.Text("Invalid logger-level. Use ERROR, INFO, or DEBUG.", statusCode: 400);
    }
    if (loggerName == "request-logger")
    {
        LogManager.RequestLevelSwitch.MinimumLevel = parsedLevel;
        return Results.Ok(loggerLevel.ToUpper());
    }
    else if (loggerName == "books-logger")
    {
        LogManager.BooksLevelSwitch.MinimumLevel = parsedLevel;
        return Results.Ok(loggerLevel.ToUpper());
    }

    return Results.Text("Invalid logger-name.", statusCode: 400);
});

app.Run();