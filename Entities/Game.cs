namespace BoardGamesStore.Entities;

public class Game
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public ICollection<GameCategory> GamesCategories { get; set; } = new List<GameCategory>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
