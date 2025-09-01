using Microsoft.EntityFrameworkCore;
using BrevilleGames.Data;

var builder = WebApplication.CreateBuilder(args);

// Only register SQL Server in non-test runs
if (!builder.Environment.IsEnvironment("Testing"))
{
    var conn = builder.Configuration.GetConnectionString("Default");
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(conn));
}

// other services...
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o =>
{
    o.AddPolicy("ui", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

// Only migrate/seed in non-test runs
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    if (!db.Games.Any())
    {
        db.Games.AddRange(
            new BrevilleGames.Models.Game { Title = "FIFA 25", Genre = "Sports", ReleaseYear = 2025, Price = 59.99m, InStock = true },
            new BrevilleGames.Models.Game { Title = "Battlefield 4", Genre = "FPS", ReleaseYear = 2013, Price = 24.99m, InStock = false }
        );
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseCors("ui");
app.MapControllers();
app.Run();

public partial class Program { }
