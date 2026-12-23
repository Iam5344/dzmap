using Microsoft.EntityFrameworkCore;
using UserManagerShop.Api.Data;
using UserManagerShop.Api.DTOs;
using UserManagerShop.Api.Models;

namespace UserManagerShop.Api.Services;

public class ShopUserService
{
    private readonly AppDbContext _db;

    public ShopUserService(AppDbContext db) => _db = db;

    public async Task<(bool Ok, string? Error, Order? Order)> CreateOrderAsync(CreateOrderDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == dto.UserId);
        if (user is null) return (false, "User not found", null);
        if (user.IsBlocked) return (false, "User is blocked", null);
        if (dto.Items.Count == 0) return (false, "Items cannot be empty", null);

        var ids = dto.Items.Select(i => i.ProductId).ToList();
        var products = await _db.Products.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);

        var order = new Order
        {
            UserId = user.Id,
            ShippingAddress = dto.ShippingAddress
        };

        decimal total = 0;
        foreach (var item in dto.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
                return (false, $"Product {item.ProductId} not found", null);
            if (product.StockQuantity < item.Quantity)
                return (false, $"Not enough stock for {product.Name}", null);

            product.StockQuantity -= item.Quantity;
            total += product.Price * item.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }

        order.TotalAmount = total;
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return (true, null, order);
    }
}
