var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseRouting();

app.MapGet("/", () => "Hello from CI/CD Pipeline! Version 1.0");

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();