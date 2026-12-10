using BoardGamesStore.Data;
using BoardGamesStore.Entities;
using Microsoft.EntityFrameworkCore;

namespace BoardGamesStore.Services;

public class OrderService
{
    private readonly StoreDbContext context;

    public OrderService(StoreDbContext context)
    {
        this.context = context;
    }

    public async Task CreateOrderAsync(int clientId, Dictionary<int, int> requestedGames)
    {
        if (requestedGames.Count == 0)
            throw new ArgumentException("An order must contain at least one game.");

        if (requestedGames.Any(item => item.Key <= 0 || item.Value <= 0))
            throw new ArgumentException("Game IDs and quantities must be positive.");

        // Serializable keeps the stock and prices read for this order stable
        // until the transaction commits. The transaction also makes stock
        // changes and order inserts all-or-nothing.
        await using var transaction = await context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable);

        try
        {
            bool clientExists = await context.Clients.AnyAsync(c => c.Id == clientId);
            if (!clientExists)
                throw new InvalidOperationException("The selected client does not exist.");

            var gameIds = requestedGames.Keys.ToList();
            var games = await context.Games
                .Where(g => gameIds.Contains(g.Id))
                .ToListAsync();

            if (games.Count != gameIds.Count)
                throw new InvalidOperationException("One or more selected games do not exist.");

            foreach (var game in games)
            {
                int requestedQuantity = requestedGames[game.Id];

                if (game.Quantity < requestedQuantity)
                    throw new InvalidOperationException(
                        $"Not enough stock for '{game.Name}'. Available: {game.Quantity}, requested: {requestedQuantity}.");
            }

            var order = new Order
            {
                ClientId = clientId,
                OrderDate = DateTime.Now
            };

            foreach (var game in games)
            {
                int quantity = requestedGames[game.Id];

                order.OrderItems.Add(new OrderItem
                {
                    GameId = game.Id,
                    Quantity = quantity,
                    UnitPrice = game.Price // Snapshot of the price at purchase time.
                });

                game.Quantity -= quantity;
            }

            context.Orders.Add(order);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            Console.WriteLine($"Order {order.Id} created successfully.");
        }
        catch
        {
            await transaction.RollbackAsync();
            context.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task PrintGamesByCategoryAsync(int categoryId)
    {
        var games = await context.GamesCategories
            .Where(gc => gc.CategoryId == categoryId)
            .Select(gc => gc.Game)
            .OrderBy(g => g.Name)
            .ToListAsync();

        foreach (var game in games)
            Console.WriteLine($"{game.Name} | Price: {game.Price:F2} | Stock: {game.Quantity}");
    }

    public async Task PrintClientOrdersAsync(int clientId)
    {
        var orders = await context.Orders
            .Where(o => o.ClientId == clientId)
            .Include(o => o.OrderItems)
            .OrderBy(o => o.OrderDate)
            .ToListAsync();

        foreach (var order in orders)
        {
            decimal total = order.OrderItems.Sum(item => item.Quantity * item.UnitPrice);
            Console.WriteLine($"Order #{order.Id} | {order.OrderDate:g} | Total: {total:F2}");
        }
    }

    public async Task PrintClientsWithoutOrdersAsync()
    {
        var clients = await context.Clients
            .Where(c => !c.Orders.Any())
            .OrderBy(c => c.Name)
            .ToListAsync();

        foreach (var client in clients)
            Console.WriteLine($"{client.Name} | {client.Email} | {client.Address}");
    }
}
