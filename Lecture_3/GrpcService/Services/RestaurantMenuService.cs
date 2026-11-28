using Grpc.Core;
using GrpcService;

namespace GrpcService.Services;

public class RestaurantMenuService : RestaurantMenu.RestaurantMenuBase
{
    private readonly object _syncRoot = new();
    private readonly List<MenuItem> _menu =
    [
        new MenuItem
        {
            Id = 1,
            Name = "Tomato soup",
            Category = "Starter",
            Type = "Tomato",
            Price = 18.00,
            Portions = 1
        },
        new MenuItem
        {
            Id = 2,
            Name = "Steak",
            Category = "Main course",
            Type = "Sirloin",
            Cooking = "medium",
            Price = 65.00,
            Portions = 1
        },
        new MenuItem
        {
            Id = 3,
            Name = "French fries",
            Category = "Side dish",
            Price = 12.00,
            Portions = 2
        }
    ];

    public override Task<Menu> ListMenu(ListMenuRequest request, ServerCallContext context)
    {
        lock (_syncRoot)
        {
            var result = new Menu();
            result.Items.AddRange(_menu.Select(item => item.Clone()));
            return Task.FromResult(result);
        }
    }

    public override Task<MenuItem> GetMenuItem(
        GetMenuItemRequest request,
        ServerCallContext context)
    {
        lock (_syncRoot)
        {
            var item = _menu.FirstOrDefault(menuItem => menuItem.Id == request.Id);
            if (item is null)
            {
                throw new RpcException(new Status(
                    StatusCode.NotFound,
                    $"Menu item with ID {request.Id} does not exist."));
            }

            return Task.FromResult(item.Clone());
        }
    }

    public override Task<MenuItem> AddMenuItem(
        AddMenuItemRequest request,
        ServerCallContext context)
    {
        lock (_syncRoot)
        {
            var item = new MenuItem
            {
                Id = _menu.Count == 0 ? 1 : _menu.Max(existing => existing.Id) + 1,
                Name = request.Name,
                Category = request.Category,
                Type = request.Type,
                Cooking = request.Cooking,
                Portions = request.Portions,
                Price = request.Price
            };

            _menu.Add(item);
            return Task.FromResult(item.Clone());
        }
    }
}
