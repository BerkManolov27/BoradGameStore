# BoardGamesStore

Console application for a board-game shop using C# and EF Core with SQL Server.

## Tables

- `Games`: game name, current price, and available quantity.
- `Categories`: category name.
- `Clients`: client name, email, and address.
- `GamesCategories`: join table for the many-to-many relationship between games and categories.
- `Orders`: order date and the client who placed the order.
- `OrderItems`: games in an order, quantity, and the unit price captured at purchase time.

`OrderItems` is required by the assignment. It ensures each game appears once per order because its primary key is `(OrderId, GameId)`.

## Requirements

- .NET 10 SDK
- SQL Server
- EF Core CLI (`dotnet-ef`)

## Setup

1. Open `appsettings.json`.
2. Replace `CHANGE_ME` with your SQL Server password. Do not commit real passwords to a public Git repository.
3. Restore packages:

   ```bash
   dotnet restore
   ```

4. Install EF Core CLI if needed:

   ```bash
   dotnet tool install --global dotnet-ef
   ```

5. Create the initial migration once:

   ```bash
   dotnet ef migrations add InitialCreate
   ```

6. Run the application:

   ```bash
   dotnet run
   ```

The application applies all pending migrations on startup and creates the `BoardGamesStore` database and tables if they do not exist. To view them in DataGrip, add a Microsoft SQL Server data source using the same server, port, username, and password as `DefaultConnection` (`localhost:1433`, database `BoardGamesStore` by default), then refresh the database tree.

On startup, the application seeds a small set of sample games, categories, and clients. Seeding is safe to repeat and preserves existing records and inventory. View the rows in DataGrip by expanding the `BoardGamesStore` database and refreshing its tables.

## Important implementation details

- The order service rejects empty orders, invalid IDs, invalid quantities, missing clients, missing games, and insufficient stock.
- The order and stock reductions run in one database transaction. If an operation fails, the transaction is rolled back.
- `UnitPrice` stores the game's price at the time of purchase. Historical order totals do not use the game's current price.
- The transaction uses SQL Server's `Serializable` isolation level to protect the stock and price reads while the order is processed.
- The composite primary key `(OrderId, GameId)` prevents the same game from being inserted twice in one order.
- Database check constraints enforce positive game prices, nonnegative stock, positive order quantities, and nonnegative purchase prices.

## Suggested tests

1. Valid order: order creation succeeds and stock decreases by the ordered quantity.
2. Price change: create an order, change the current game price, then verify the old order total remains unchanged.
3. Quantity zero: order is rejected and no stock or order rows change.
4. Negative quantity: order is rejected and no stock or order rows change.
5. Insufficient stock: order is rejected and no stock or order rows change.
6. Unknown client or game: order is rejected and no partial changes are saved.
7. Client without orders: the client appears in the final query.

## Notes

The project uses the table names agreed in the assignment: `Games`, `Categories`, `Clients`, `GamesCategories`, and `Orders`. `OrderItems` is the additional detail table required to store the multiple games in each order.

Made by Berk Manolov & AI
