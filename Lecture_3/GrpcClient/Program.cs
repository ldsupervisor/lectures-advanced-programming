using Grpc.Net.Client;
using GrpcService;

using var channel = GrpcChannel.ForAddress("http://localhost:5062");
var client = new RestaurantMenu.RestaurantMenuClient(channel);

Console.WriteLine("Restaurant menu:");
await DisplayMenuAsync(client);

var addedItem = await client.AddMenuItemAsync(new AddMenuItemRequest
{
    Name = "Seasonal salad",
    Category = "Side dish",
    Portions = 1,
    Price = 16.00
});

Console.WriteLine($"\nAdded to menu: {addedItem.Name} (ID: {addedItem.Id})");

var menuItem = await client.GetMenuItemAsync(new GetMenuItemRequest { Id = addedItem.Id });
Console.WriteLine($"Retrieved menu item: {menuItem.Name}, price: {menuItem.Price:0.00} PLN");

Console.WriteLine("\nMenu after adding the item:");
await DisplayMenuAsync(client);

static async Task DisplayMenuAsync(RestaurantMenu.RestaurantMenuClient client)
{
    var menu = await client.ListMenuAsync(new ListMenuRequest());

    foreach (var item in menu.Items)
    {
        var details = string.IsNullOrWhiteSpace(item.Type) ? string.Empty : $" ({item.Type})";
        Console.WriteLine($"- [{item.Id}] {item.Name}{details} - {item.Category}, {item.Price:0.00} PLN");
    }
}
