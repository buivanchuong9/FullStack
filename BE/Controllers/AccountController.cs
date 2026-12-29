using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

// Người dùng tự xem và sửa tài khoản của mình
[Authorize]
public class AccountController : BaseController
{
    private readonly AppDbContext _db;

    public AccountController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Get()
    {
        var user = _db.Users.Find(UserId);
        if (user == null) return Error(404, "Không tìm thấy tài khoản");
        return Ok(new { user.Id, user.FullName, user.Email, user.Phone, user.Role });
    }

    [HttpPut]
    public IActionResult Update(ProfileRequest request)
    {
        var user = _db.Users.Find(UserId);
        if (user == null) return Error(404, "Không tìm thấy tài khoản");

        user.FullName = request.FullName;
        user.Phone = request.Phone;
        _db.SaveChanges();
        return NoContent();
    }

    [HttpPut("password")]
    public IActionResult ChangePassword(ChangePasswordRequest request)
    {
        var user = _db.Users.Find(UserId);
        if (user == null) return Error(404, "Không tìm thấy tài khoản");

        var hasher = new PasswordHasher<User>();
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, request.OldPassword) == PasswordVerificationResult.Failed)
            return Error(400, "Mật khẩu cũ không đúng");

        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
        _db.SaveChanges();
        return NoContent();
    }
}
