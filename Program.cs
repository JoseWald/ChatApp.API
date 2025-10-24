using ChatApp;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();
builder.Services.AddDbContext<ChatDbContext>(options =>
    options.UseSqlite("Data Source=chatapp.db"));

var app = builder.Build();
app.MapHub<ChatHub>("/chatHub");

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


// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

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
.WithName("GetWeatherForecast")
.WithOpenApi();

app.MapGet("/", () => Results.Ok("Bienvenue sur l'API ChatApp 🚀"));


app.MapGet("/users", async (ChatDbContext db) =>
    await db.Users
        .OrderBy(u => u.Username)
        .ToListAsync());

app.MapGet("/users/online", async (ChatDbContext db) =>
    await db.Users
        .Where(u => u.IsOnline)
        .OrderBy(u => u.Username)
        .ToListAsync());


app.MapPost("/login", async (UserLogin login, ChatDbContext db) =>
{
    var user = await db.Users
        .FirstOrDefaultAsync(u => u.Username == login.Username && u.PasswordHash == login.PasswordHash);

    if (user == null)
        return Results.Unauthorized();

    user.IsOnline = true;
    user.LastSeen = DateTime.UtcNow;

    db.ActionLogs.Add(new ActionLog
    {
        Id = Guid.NewGuid(),
        UserId = user.Id,
        ActionType = "Login",
        Description = $"Utilisateur {user.Username} connecté",
        Timestamp = DateTime.UtcNow
    });
    
    db.LogAction(user.Id, "Login", $"Utilisateur {user.Username} connecté");

    await db.SaveChangesAsync();
    return Results.Ok(user);
});

app.MapPost("/logout", async (UserLogin login, ChatDbContext db) =>
{
    var user = await db.Users
        .FirstOrDefaultAsync(u => u.Username == login.Username && u.PasswordHash == login.PasswordHash);

    if (user == null)
        return Results.Unauthorized();

    user.IsOnline = false;
    user.LastSeen = DateTime.UtcNow;

    db.ActionLogs.Add(new ActionLog
    {
        Id = Guid.NewGuid(),
        UserId = user.Id,
        ActionType = "Logout",
        Description = $"Utilisateur {user.Username} déconnecté",
        Timestamp = DateTime.UtcNow
    });

    db.LogAction(user.Id, "Logout", $"Utilisateur {user.Username} déconnecté");

    await db.SaveChangesAsync();
    return Results.Ok($"Déconnexion réussie pour {user.Username}");
});

app.MapPost("/messages", async (Message message, ChatDbContext db, IHubContext<ChatHub> hub) =>
{
    message.Timestamp = DateTime.UtcNow;
    db.Messages.Add(message);

    db.ActionLogs.Add(new ActionLog
    {
        Id = Guid.NewGuid(),
        UserId = message.SenderId,
        ActionType = "SendMessage",
        Description = $"Message envoyé à {message.ReceiverId}",
        Timestamp = DateTime.UtcNow
    });

    await db.SaveChangesAsync();

    // Diffusion via SignalR
    await hub.Clients.All.SendAsync("ReceiveMessage", message);
    db.LogAction(message.SenderId, "SendMessage", $"Message envoyé à {message.ReceiverId}");

    return Results.Created($"/messages/{message.Id}", message);
});

app.MapGet("/messages/received/{userId:guid}", async (Guid userId, ChatDbContext db) =>
    await db.Messages
        .Where(m => m.ReceiverId == userId)
        .OrderByDescending(m => m.Timestamp)
        .ToListAsync());

app.MapGet("/messages", async (ChatDbContext db) =>
    await db.Messages
        .OrderByDescending(m => m.Timestamp)
        .ToListAsync());

app.MapPost("/files", async ([FromBody] FileTransfer file, ChatDbContext db, IHubContext<ChatHub> hub) =>
{
    file.UploadedAt = DateTime.UtcNow;

    var message = await db.Messages.FindAsync(file.MessageId);
    if (message == null)
        return Results.BadRequest("Message introuvable");

    file.Message = message;
    db.FileTransfers.Add(file);

    db.ActionLogs.Add(new ActionLog
    {
        Id = Guid.NewGuid(),
        UserId = message.SenderId,
        ActionType = "SendFile",
        Description = $"Fichier envoyé : {file.FileName}",
        Timestamp = DateTime.UtcNow
    });

    await db.SaveChangesAsync();
    await hub.Clients.All.SendAsync("ReceiveFile", file);
    db.LogAction(message.SenderId, "SendFile", $"Fichier envoyé : {file.FileName}");

    return Results.Created($"/files/{file.Id}", file);
});

app.MapGet("/files", async (ChatDbContext db) =>
    await db.FileTransfers
        .OrderByDescending(f => f.UploadedAt)
        .ToListAsync());

app.MapGet("/files/received/{userId:guid}", async (Guid userId, ChatDbContext db) =>
    await db.FileTransfers
        .Where(f => f.Message.ReceiverId == userId)
        .OrderByDescending(f => f.UploadedAt)
        .ToListAsync());

app.MapGet("/logs", async (ChatDbContext db) =>
    await db.ActionLogs
        .OrderByDescending(log => log.Timestamp)
        .ToListAsync());

app.MapGet("/logs/{userId:guid}", async (Guid userId, ChatDbContext db) =>
    await db.ActionLogs
        .Where(log => log.UserId == userId)
        .OrderByDescending(log => log.Timestamp)
        .ToListAsync());




app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
