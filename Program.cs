using KaplatEx3_Server;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:8574");

builder.Services.AddSingleton<BookStore>();

var app = builder.Build();

// --- ENDPOINTS ---

app.MapGet("/books/health", () => "OK"); // Health Check: Returns the string OK (not JSON)

app.Run();