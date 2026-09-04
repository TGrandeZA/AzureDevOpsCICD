var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseRouting();

app.MapGet("/", () => " CI/CD Pipeline Success! Auto-deployed from code change. Test: 2 ✅");

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();