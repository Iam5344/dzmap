using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagerShop.Api.Data;
using UserManagerShop.Api.DTOs;
using UserManagerShop.Api.Models;
using UserManagerShop.Api.Services;

namespace UserManagerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShopController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ShopUserService _shopService;

    public ShopController(AppDbContext db, ShopUserService shopService)
    {
        _db = db;
        _shopService = shopService;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories() => Ok(await _db.Categories.ToListAsync());

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
    {
        var cat = new Category { Name = dto.Name };
        _db.Categories.Add(cat);
        await _db.SaveChangesAsync();
        return Ok(cat);
    }

    [HttpGet("products")]
    public async Task<IActionResult> GetProducts() =>
        Ok(await _db.Products.Include(p => p.Category).ToListAsync());

    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct(CreateProductDto dto)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return BadRequest("Category not found");

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return Ok(product);
    }

    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders() =>
        Ok(await _db.Orders.Include(o => o.Items).ToListAsync());

    [HttpPost("orders")]
    public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
    {
        var (ok, error, order) = await _shopService.CreateOrderAsync(dto);
        return ok ? Ok(order) : BadRequest(error);
    }
}
