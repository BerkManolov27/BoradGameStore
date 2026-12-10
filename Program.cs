using System.Resources;
using BoardGamesStore.Data;
using BoardGamesStore.Seeders;
using Microsoft.Data.SqlClient;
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
        
        GetALlGames(context);
        GetExpensiveGames(context);
        GetAllClientsWithoutOrders(context);
        
        //await context.Database.MigrateAsync();
        //await StoreSeeder.SeedAsync(context);

        /*Console.WriteLine(
            $"Database ready: {await context.Games.CountAsync()} games, " +
            $"{await context.Categories.CountAsync()} categories, " +
            $"{await context.Clients.CountAsync()} clients, " +
            $"{await context.GamesCategories.CountAsync()} game-category links, " +
            $"{await context.Orders.CountAsync()} orders, " +
            $"{await context.OrderItems.CountAsync()} order items.");
            */
        
        
    }

    static void GetALlGames(StoreDbContext context)
    {
        Console.WriteLine("All Games in the Database:");
        var games = context.Games.ToList();
        foreach (var game in games)
        {
            Console.WriteLine($"Game: {game.Name} - Price: {game.Price}");
        }
    }

    static void GetAllClientsWithoutOrders(StoreDbContext context)
    {
        Console.WriteLine("Clients without Orders:");
        var clients = context.Clients.ToList();
        foreach (var client in clients)
        {
            if (!context.Orders.Any(o => o.ClientId == client.Id))
            {
                Console.WriteLine($"Client: {client.Name} - Email: {client.Email}");
            }
        }
    }

    static void GetExpensiveGames(StoreDbContext context)
    {
        Console.WriteLine("Expensive Games (Price > 40):");
       var expensiveGames = context.Games.Where(g => g.Price > 40).ToList();
       foreach (var game in expensiveGames)
       {
           Console.WriteLine($"Expensive Game: {game.Name} - Price: {game.Price}");
       }
    }
}