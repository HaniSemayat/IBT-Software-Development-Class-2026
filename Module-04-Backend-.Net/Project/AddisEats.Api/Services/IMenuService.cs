using AddisEats.Api.Common;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IMenuService
{
    IReadOnlyList<MenuItem> GetByRestaurantId(int restaurantId);
    Result<MenuItem> GetById(int id);
    Result<MenuItem> Create(int restaurantId, string name, string description,
        decimal priceEtb, string category, bool isAvailable);
    Result<MenuItem> Update(int restaurantId, int menuItemId, string name,
        string description, decimal priceEtb, string category, bool isAvailable);
}