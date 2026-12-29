using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

// Quản lý tài khoản (chỉ Admin)
[Authorize(Roles = Roles.Admin)]
public class UsersController : BaseController
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    // GET api/users?role=Specialist
    [HttpGet]
    public IActionResult GetAll(string? role)
    {
        var users = _db.Users
            .Where(u => role == null || u.Role == role)
            .OrderBy(u => u.Id)
            .Select(u => new { u.Id, u.FullName, u.Email, u.Phone, u.Role })
            .ToList();
        return Ok(users);
    }

    [HttpPost]
    public IActionResult Create(CreateUserRequest request)
    {
        if (request.Role is not (Roles.Parent or Roles.Specialist or Roles.Admin))
            return BadRequest(new { message = "Vai trò không hợp lệ" });

        var email = request.Email.Trim().ToLower();
        if (_db.Users.Any(u => u.Email == email))
            return BadRequest(new { message = "Email đã được sử dụng" });

        var user = new User { FullName = request.FullName, Email = email, Phone = request.Phone, Role = request.Role };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);
        _db.Users.Add(user);
        _db.SaveChanges();

        return Ok(new { user.Id });
    }

    // Sửa thông tin, đặt lại mật khẩu
    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateUserRequest request)
    {
        var user = _db.Users.Find(id);
        if (user == null) return NotFound();

        if (!string.IsNullOrEmpty(request.NewPassword))
        {
            if (request.NewPassword.Length < 6)
                return BadRequest(new { message = "Mật khẩu ít nhất 6 ký tự" });
            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.NewPassword);
        }
        user.FullName = request.FullName;
        user.Phone = request.Phone;
        _db.SaveChanges();
        return NoContent();
    }
}
