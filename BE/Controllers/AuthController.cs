using BE.Data;
using BE.Dtos;
using BE.Models;
using BE.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

public class AuthController : BaseController
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;

    public AuthController(AppDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    // Đăng ký: chỉ tạo tài khoản phụ huynh
    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLower();
        if (_db.Users.Any(u => u.Email == email))
            return BadRequest(new { message = "Email đã được sử dụng" });

        var user = new User { FullName = request.FullName, Email = email, Phone = request.Phone, Role = Roles.Parent };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);
        _db.Users.Add(user);
        _db.SaveChanges();

        return Ok(LoginResult(user));
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLower();
        var user = _db.Users.FirstOrDefault(u => u.Email == email);

        if (user == null || new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password)
                == PasswordVerificationResult.Failed)
            return BadRequest(new { message = "Sai email hoặc mật khẩu" });

        return Ok(LoginResult(user));
    }

    private object LoginResult(User user) => new
    {
        token = _tokenService.CreateToken(user),
        user = new { user.Id, user.FullName, user.Email, user.Role }
    };
}
