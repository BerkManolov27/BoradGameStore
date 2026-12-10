namespace BoardGamesStore.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<GameCategory> GamesCategories { get; set; } = new List<GameCategory>();
}
