using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagerShop.Api.Data;
using UserManagerShop.Api.DTOs;
using UserManagerShop.Api.Models;

namespace UserManagerShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Users.Select(u => new { u.Id, u.FullName, u.Email, u.Role, u.IsBlocked }).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            return Conflict("Email already exists");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = DbSeeder.Hash(dto.Password),
            Role = dto.Role
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = user.Id }, new { user.Id, user.FullName, user.Email, user.Role });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateUserDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null) return NotFound();

        user.FullName = dto.FullName;
        user.Role = dto.Role;
        user.IsBlocked = dto.IsBlocked;
        await _db.SaveChangesAsync();
        return Ok(new { user.Id, user.FullName, user.Email, user.Role, user.IsBlocked });
    }
}
