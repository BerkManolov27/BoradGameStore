namespace BoardGamesStore.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
