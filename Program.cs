using BoardGamesStore.Data;
using BoardGamesStore.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BoardGamesStore;

internal class Program
{
    private static async Task Main()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        string connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection is missing.");

        var options = new DbContextOptionsBuilder<StoreDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        await using var context = new StoreDbContext(options);
        await context.Database.MigrateAsync();
        await StoreSeeder.SeedAsync(context);

        Console.WriteLine(
            $"Database ready: {await context.Games.CountAsync()} games, " +
            $"{await context.Categories.CountAsync()} categories, " +
            $"{await context.Clients.CountAsync()} clients, " +
            $"{await context.GamesCategories.CountAsync()} game-category links, " +
            $"{await context.Orders.CountAsync()} orders, " +
            $"{await context.OrderItems.CountAsync()} order items.");
    }
}