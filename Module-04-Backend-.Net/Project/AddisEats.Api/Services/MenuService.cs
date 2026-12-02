using AddisEats.Api.Common;
using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    public IReadOnlyList<MenuItem> GetByRestaurantId(int restaurantId)
    {
        return MenuStore.Items
            .Where(item => item.RestaurantId == restaurantId)
            .OrderBy(item => item.Id)
            .ToList();
    }

    public Result<MenuItem> GetById(int id)
    {
        var item = MenuStore.Items.FirstOrDefault(x => x.Id == id);

        if (item is null)
            return Result<MenuItem>.Fail(
                "MENU_ITEM_NOT_FOUND",
                $"Menu item {id} was not found.", 404);

        return Result<MenuItem>.Ok(item);
    }

    public Result<MenuItem> Create(
        int restaurantId, string name, string description,
        decimal priceEtb, string category, bool isAvailable)
    {
        var item = new MenuItem(
            MenuStore.Items.Count == 0 ? 1 : MenuStore.Items.Max(x => x.Id) + 1,
            restaurantId,
            name.Trim(),
            description.Trim(),
            priceEtb,
            category.Trim(),
            isAvailable);

        MenuStore.Items.Add(item);
        return Result<MenuItem>.Ok(item);
    }

    public Result<MenuItem> Update(
        int restaurantId, int menuItemId, string name, string description,
        decimal priceEtb, string category, bool isAvailable)
    {
        var index = MenuStore.Items.FindIndex(
            x => x.Id == menuItemId && x.RestaurantId == restaurantId);

        if (index < 0)
            return Result<MenuItem>.Fail(
                "MENU_ITEM_NOT_FOUND",
                $"Menu item {menuItemId} was not found in this restaurant.", 404);

        var updated = MenuStore.Items[index] with
        {
            Name = name.Trim(),
            Description = description.Trim(),
            PriceEtb = priceEtb,
            Category = category.Trim(),
            IsAvailable = isAvailable
        };

        MenuStore.Items[index] = updated;
        return Result<MenuItem>.Ok(updated);
    }
}