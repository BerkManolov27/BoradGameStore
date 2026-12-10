
using BoardGamesStore.Data;
using BoardGamesStore.Entities;
using Microsoft.EntityFrameworkCore;

namespace BoardGamesStore.Seeders;

public static class StoreSeeder
{
    public static async Task SeedAsync(StoreDbContext context)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        var strategy = new Category { Name = "Strategy" };
        var family = new Category { Name = "Family" };
        var party = new Category { Name = "Party" };
        var adventure = new Category { Name = "Adventure" };

        await AddMissingAsync(
            context.Categories,
            new[] { strategy, family, party, adventure },
            category => category.Name);

        var catan = new Game
        {
            Name = "Catan",
            Price = 49.99m,
            Quantity = 20
        };

        var monopoly = new Game
        {
            Name = "Monopoly",
            Price = 39.99m,
            Quantity = 15
        };

        var dixit = new Game
        {
            Name = "Dixit",
            Price = 34.99m,
            Quantity = 10
        };

        var ticketToRide = new Game
        {
            Name = "Ticket to Ride",
            Price = 54.99m,
            Quantity = 8
        };

        var uno = new Game
        {
            Name = "UNO",
            Price = 9.99m,
            Quantity = 30
        };

        await AddMissingAsync(
            context.Games,
            new[] { catan, monopoly, dixit, ticketToRide, uno },
            game => game.Name);

        var client1 = new Client
        {
            Name = "Ivan Ivanov",
            Email = "ivan@gmail.com",
            Address = "Sofia, Bulgaria"
        };

        var client2 = new Client
        {
            Name = "Maria Petrova",
            Email = "maria@gmail.com",
            Address = "Plovdiv, Bulgaria"
        };

        var client3 = new Client
        {
            Name = "Georgi Georgiev",
            Email = "georgi@gmail.com",
            Address = "Varna, Bulgaria"
        };

        var client4 = new Client
        {
            Name = "Petar Dimitrov",
            Email = "petar@gmail.com",
            Address = "Burgas, Bulgaria"
        };

        await AddMissingAsync(
            context.Clients,
            new[] { client1, client2, client3, client4 },
            client => client.Email);

        await context.SaveChangesAsync();

        var savedCategories = await context.Categories.ToDictionaryAsync(
            category => category.Name,
            StringComparer.OrdinalIgnoreCase);
        var savedGames = await context.Games.ToDictionaryAsync(
            game => game.Name,
            StringComparer.OrdinalIgnoreCase);
        var savedClients = await context.Clients.ToDictionaryAsync(
            client => client.Email,
            StringComparer.OrdinalIgnoreCase);

        strategy = savedCategories["Strategy"];
        family = savedCategories["Family"];
        party = savedCategories["Party"];
        adventure = savedCategories["Adventure"];
        catan = savedGames["Catan"];
        monopoly = savedGames["Monopoly"];
        dixit = savedGames["Dixit"];
        ticketToRide = savedGames["Ticket to Ride"];
        uno = savedGames["UNO"];
        client1 = savedClients["ivan@gmail.com"];

        var categoryLinks = new (Game Game, Category Category)[]
        {
            (catan, strategy),
            (catan, family),
            (monopoly, family),
            (monopoly, strategy),
            (dixit, party),
            (dixit, family),
            (ticketToRide, adventure),
            (ticketToRide, strategy),
            (uno, party),
            (uno, family)
        };

        var existingLinks = (await context.GamesCategories
                .Select(link => new { link.GameId, link.CategoryId })
                .ToListAsync())
            .Select(link => (link.GameId, link.CategoryId))
            .ToHashSet();

        foreach (var (game, category) in categoryLinks)
        {
            if (existingLinks.Add((game.Id, category.Id)))
            {
                context.GamesCategories.Add(new GameCategory
                {
                    GameId = game.Id,
                    CategoryId = category.Id
                });
            }
        }

        await context.SaveChangesAsync();

        if (!await context.Orders.AnyAsync(order => order.ClientId == client1.Id))
        {
            var sampleOrderGames = new[] { catan, ticketToRide };
            const int sampleQuantity = 1;

            foreach (var game in sampleOrderGames)
            {
                if (game.Quantity < sampleQuantity)
                {
                    throw new InvalidOperationException(
                        $"Cannot seed the sample order: '{game.Name}' is out of stock.");
                }

                game.Quantity -= sampleQuantity;
            }

            var sampleOrder = new Order
            {
                ClientId = client1.Id,
                OrderDate = DateTime.UtcNow,
                OrderItems =
                {
                    new OrderItem
                    {
                        GameId = catan.Id,
                        Quantity = sampleQuantity,
                        UnitPrice = catan.Price
                    },
                    new OrderItem
                    {
                        GameId = ticketToRide.Id,
                        Quantity = sampleQuantity,
                        UnitPrice = ticketToRide.Price
                    }
                }
            };

            context.Orders.Add(sampleOrder);
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static async Task AddMissingAsync<TEntity>(
        DbSet<TEntity> dbSet,
        IEnumerable<TEntity> items,
        Func<TEntity, string> keySelector)
        where TEntity : class
    {
        var existingKeys = (await dbSet.ToListAsync())
            .Select(keySelector)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var item in items)
        {
            if (existingKeys.Add(keySelector(item)))
                dbSet.Add(item);
        }
    }
}
