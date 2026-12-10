namespace BoardGamesStore.Entities;

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Address { get; set; } = null!;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
