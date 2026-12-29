using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

// Hồ sơ giới thiệu bác sĩ (ai cũng xem được, không trả về email, số điện thoại)
public class SpecialistsController : BaseController
{
    private readonly AppDbContext _db;

    public SpecialistsController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult GetAll() =>
        Ok(Profiles(_db.Users.Where(u => u.Role == Roles.Specialist)).ToList());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var profile = Profiles(_db.Users.Where(u => u.Id == id && u.Role == Roles.Specialist)).FirstOrDefault();
        return profile == null ? NotFound() : Ok(profile);
    }

    // Admin sửa hồ sơ của mọi bác sĩ, bác sĩ chỉ sửa của mình
    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Specialist)]
    public IActionResult Update(int id, SpecialistRequest request)
    {
        if (User.IsInRole(Roles.Specialist) && id != UserId) return Forbid();

        var user = _db.Users.FirstOrDefault(u => u.Id == id && u.Role == Roles.Specialist);
        if (user == null) return NotFound();

        user.Title = request.Title;
        user.Specialty = request.Specialty;
        user.Degree = request.Degree;
        user.Experience = request.Experience;
        user.Bio = request.Bio;
        user.PhotoUrl = request.PhotoUrl;
        _db.SaveChanges();
        return NoContent();
    }

    private static IQueryable<object> Profiles(IQueryable<User> query) => query
        .OrderBy(u => u.Id)
        .Select(u => new { u.Id, u.FullName, u.Title, u.Specialty, u.Degree, u.Experience, u.Bio, u.PhotoUrl });
}
