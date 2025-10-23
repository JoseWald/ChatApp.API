using ChatApp;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ChatDbContext>(options =>
    options.UseSqlite("Data Source=chatapp.db"));

var app = builder.Build();
/*
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ChatDbContext>();

    if (!db.Users.Any())
    {
        db.Users.AddRange(
            new User
            {
                Id = Guid.NewGuid(),
                Username = "Alice",
                Email = "alice@example.com",
                PasswordHash = "hashed-password-1",
                IsOnline = false
            },
            new User
            {
                Id = Guid.NewGuid(),
                Username = "Bob",
                Email = "bob@example.com",
                PasswordHash = "hashed-password-2",
                IsOnline = false
            },
            new User
            {
                Id = Guid.NewGuid(),
                Username = "Charlie",
                Email = "charlie@example.com",
                PasswordHash = "hashed-password-3",
                IsOnline = false
            }
        );

        db.SaveChanges();
    }
}
*/

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})


app.MapGet("/users", async (ChatDbContext db) =>
    await db.Users
        .OrderBy(u => u.Username)
        .ToListAsync());

.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
