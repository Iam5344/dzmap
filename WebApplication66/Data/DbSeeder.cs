using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using UserManagerShop.Api.Models;

namespace UserManagerShop.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    FullName = "Admin",
                    Email = "admin@shop.local",
                    PasswordHash = Hash("Admin123!"),
                    Role = "Admin"
                },
                new User
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    FullName = "Customer",
                    Email = "user@shop.local",
                    PasswordHash = Hash("User123!"),
                    Role = "Customer"
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            var cat = new Category { Name = "Electronics" };
            db.Categories.Add(cat);
            await db.SaveChangesAsync();

            db.Products.AddRange(
                new Product { Name = "Keyboard", Price = 80m, StockQuantity = 10, CategoryId = cat.Id },
                new Product { Name = "Mouse", Price = 45m, StockQuantity = 20, CategoryId = cat.Id }
            );
            await db.SaveChangesAsync();
        }
    }

    public static string Hash(string password) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password)));
}
