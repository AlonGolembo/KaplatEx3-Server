using KaplatEx3_Server;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IO.Pipelines;
using System.Xml.Linq;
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
    Utils.RequestInfoLog("/book", "POST", out Stopwatch stopWatch, out int reqNum);

    try
    {
        int bookNumberBefore = store.GetTotalBookCount();
        int assignedId = store.GetNextId();
        
        int resultId = store.AddBook(newBook);

        if (resultId == -1)
        {
            string errorText = $"Book with the title [{newBook.title}] already exists in the system";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog); // Log to books-logger at ERROR level

            return Results.Conflict(new { errorMessage = errorText });
        }

        if (resultId == -2)
        {
            string errorText = $"Can’t create new Book that its year [{newBook.year}] is not in the accepted range [1940 -> 2100]";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog);

            return Results.Conflict(new { errorMessage = errorText });
        }

        if (resultId == -3)
        {
            string errorText = $"Can’t create new Book with negative price";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog);

            return Results.Conflict(new { errorMessage = errorText });

        }

        string bookInfo = LogManager.FormatLogLine("INFO", $"Creating new Book with Title [{newBook.title}]", reqNum);
        LogManager.BooksLogger.Information(bookInfo);

        string bookDebug = LogManager.FormatLogLine("DEBUG", $"Currently there are {bookNumberBefore} Books in the system. New Book will be assigned with id {assignedId}", reqNum);
        LogManager.BooksLogger.Debug(bookDebug);

        return Results.Ok(new { result = resultId });
    }
    finally
    {
        Utils.RequestDebugLog(stopWatch, reqNum);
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
    Utils.RequestInfoLog("/books/total", "GET", out Stopwatch stopWatch, out int reqNum);

    try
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
        string bookInfo = LogManager.FormatLogLine("INFO", $"Total Books found for requested filters is {filteredBooksCount}", reqNum);
        LogManager.BooksLogger.Information(bookInfo);
        return Results.Ok(new { result = filteredBooksCount });

    }
    finally
    {
        Utils.RequestDebugLog(stopWatch, reqNum);
    }
    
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
    Utils.RequestInfoLog("/books", "GET", out Stopwatch stopWatch, out int reqNum);

    try
    {
        var parsedGenres = Utils.ParseGenres(genres);

        if (parsedGenres == null && !string.IsNullOrEmpty(genres))
        {
            return Results.BadRequest(new { errorMessage = "Invalid genre provided" });
        }

        // 2. Get the filtered count from your BookStore logic
        List<Book> filteredBooks = store.GetFilteredBooks(author, pbt, plt, ybt, ylt, parsedGenres);
        int filteredBooksCount = filteredBooks.Count();

        // 3. Return the list of books in the required result envelope
        string bookInfo = LogManager.FormatLogLine("INFO", $"Total Books found for requested filters is {filteredBooksCount}", reqNum);
        LogManager.BooksLogger.Information(bookInfo);
        return Results.Ok(new { result = filteredBooks });
    }
    finally
    {
        Utils.RequestDebugLog(stopWatch, reqNum);
    }
    
});

// GET single book data endpoint
app.MapGet("/book", (int id, BookStore store) =>
{
    Utils.RequestInfoLog("/book", "GET", out Stopwatch stopWatch, out int reqNum);

    try
    {
        var book = store.GetBookById(id);

        // In case the book id doesn't exist
        if (book == null)
        {
            string errorText = $"no such Book with id {id}";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog);
            return Results.NotFound(new { errorMessage = errorText });
        }

        // Success: Returns the book object directly as JSON
        string bookDebug = LogManager.FormatLogLine("DEBUG", $"Fetching book id {id} details", reqNum);
        LogManager.BooksLogger.Debug(bookDebug);
        return Results.Ok(new { result = book });
    }
    finally
    {
        Utils.RequestDebugLog(stopWatch, reqNum);
    }
    
});

app.MapPut("/book", (int id, int price, BookStore store) =>
{
    Utils.RequestInfoLog("/book", "PUT", out Stopwatch stopWatch, out int reqNum);

    try
    {
        int oldPrice = store.UpdateBookPrice(id, price);

        if (oldPrice == -1)
        {
            string errorText = $"no such Book with id {id}";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog);

            return Results.NotFound(new { errorMessage = errorText });
        }

        if (oldPrice == -2)
        {
            string errorText = $"price update for Book {id} must be a positive integer";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog);

            return Results.Conflict(new { errorMessage = errorText });
        }

        string updateInfo = LogManager.FormatLogLine("INFO", $"Update Book id [{id}] price to {price}", reqNum);
        LogManager.BooksLogger.Information(updateInfo);

        string bookDebug = LogManager.FormatLogLine("DEBUG", $"Book [{store.GetBookById(id).title}] price change: {oldPrice} --> {price}", reqNum);
        LogManager.BooksLogger.Debug(bookDebug);

        return Results.Ok(new { result = oldPrice });
    }
    finally
    {
        Utils.RequestDebugLog(stopWatch, reqNum);
    }
    
});

app.MapDelete("/book", (int id, BookStore store) =>
{
    Utils.RequestInfoLog("/book", "DELETE", out Stopwatch stopWatch, out int reqNum);
    try
    {
        string deletedBookTitle = store.GetBookById(id).title;
        int remainingCount = store.DeleteBookFromInventory(id);

        if (remainingCount == -1)
        {
            string errorText = $"no such Book with id {id}";
            string errorLog = LogManager.FormatLogLine("ERROR", errorText, reqNum);
            LogManager.BooksLogger.Error(errorLog);

            return Results.NotFound(new { errorMessage = $"Error: no such book with id {id}" });
        }

        string deleteInfo = LogManager.FormatLogLine("INFO", $"Removing book [{deletedBookTitle}]", reqNum);
        LogManager.BooksLogger.Information(deleteInfo);

        string bookDebug = LogManager.FormatLogLine("DEBUG", $"After removing book [{deletedBookTitle}] id: [{id}] there are {remainingCount} books in the system", reqNum);
        LogManager.BooksLogger.Debug(bookDebug);

        return Results.Ok(new { result = remainingCount });
    }
    finally
    {
        Utils.RequestDebugLog(stopWatch, reqNum);
    }
});

// GET /logs/level
app.MapGet("/logs/level", ([FromQuery(Name = "logger-name")] string loggerName) =>
{
    Utils.RequestInfoLog("/logs/level", "GET", out Stopwatch stopWatch, out int reqNum);

    try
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

        return Results.BadRequest(new { errorMessage = "Invalid logger-name. Choose 'request-logger' or 'books-logger'." });
    }
    finally
    {
        Utils.RequestDebugLog(stopWatch, reqNum);
    }
    
});

// PUT /logs/level
app.MapPut("/logs/level", (
    [FromQuery(Name = "logger-name")] string loggerName,
    [FromQuery(Name = "logger-level")] string loggerLevel) =>
{
    Utils.RequestInfoLog("/logs/level", "PUT", out Stopwatch stopWatch, out int reqNum);
    try
    {
        // Validate and parse the incoming level string
        if (!Enum.TryParse<Serilog.Events.LogEventLevel>(loggerLevel, true, out var parsedLevel))
        {
            return Results.BadRequest(new { errorMessage = "Invalid logger-level. Use ERROR, INFO, or DEBUG." });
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

        return Results.BadRequest(new { errorMessage = "Invalid logger-name." });
    }
    finally
    {
        Utils.RequestDebugLog(stopWatch, reqNum);
    }
});

app.Run();