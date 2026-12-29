using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[Authorize]
public class ChildrenController : BaseController
{
    private readonly AppDbContext _db;

    public ChildrenController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult GetAll()
    {
        IQueryable<Child> query = _db.Children;
        if (User.IsInRole(Roles.Parent)) query = query.Where(c => c.ParentId == UserId);
        if (User.IsInRole(Roles.Specialist)) query = query.Where(c => c.SpecialistId == UserId);

        return Ok(ToResult(query.OrderBy(c => c.Id)).ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var child = _db.Children.Find(id);
        if (child == null) return NotFound();
        if (!CanAccess(child)) return Forbid();

        return Ok(ToResult(_db.Children.Where(c => c.Id == id)).First());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Parent)]
    public IActionResult Create(ChildRequest request)
    {
        if (request.BirthDate > DateOnly.FromDateTime(DateTime.Today))
            return BadRequest(new { message = "Ngày sinh không hợp lệ" });

        var child = new Child { ParentId = UserId };
        Copy(request, child);
        _db.Children.Add(child);
        _db.SaveChanges();
        return Ok(new { child.Id });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Parent + "," + Roles.Admin)]
    public IActionResult Update(int id, ChildRequest request)
    {
        var child = _db.Children.Find(id);
        if (child == null) return NotFound();
        if (!CanAccess(child)) return Forbid();
        if (request.BirthDate > DateOnly.FromDateTime(DateTime.Today))
            return BadRequest(new { message = "Ngày sinh không hợp lệ" });

        Copy(request, child);
        _db.SaveChanges();
        return NoContent();
    }

    // Admin phân công bác sĩ
    [HttpPut("{id}/specialist")]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Assign(int id, AssignRequest request)
    {
        var child = _db.Children.Find(id);
        if (child == null) return NotFound();
        if (request.SpecialistId != null &&
            !_db.Users.Any(u => u.Id == request.SpecialistId && u.Role == Roles.Specialist))
            return BadRequest(new { message = "Bác sĩ không tồn tại" });

        child.SpecialistId = request.SpecialistId;
        _db.SaveChanges();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Parent + "," + Roles.Admin)]
    public IActionResult Delete(int id)
    {
        var child = _db.Children.Find(id);
        if (child == null) return NotFound();
        if (!CanAccess(child)) return Forbid();

        // Xóa hồ sơ sẽ xóa luôn lịch hẹn và buổi học của trẻ
        _db.Children.Remove(child);
        _db.SaveChanges();
        return NoContent();
    }

    private static void Copy(ChildRequest request, Child child)
    {
        child.FullName = request.FullName;
        child.BirthDate = request.BirthDate!.Value;
        child.Gender = request.Gender;
        child.Note = request.Note;
        child.Address = request.Address;
        child.Diagnosis = request.Diagnosis;
        child.Goal = request.Goal;
    }

    // Chỉ trả về các trường cần thiết (không lộ mật khẩu)
    private static IQueryable<object> ToResult(IQueryable<Child> query) => query.Select(c => new
    {
        c.Id,
        c.FullName,
        c.BirthDate,
        c.Gender,
        c.Note,
        c.Address,
        c.Diagnosis,
        c.Goal,
        c.SpecialistId,
        ParentName = c.Parent!.FullName,
        ParentPhone = c.Parent.Phone,
        SpecialistName = c.Specialist == null ? null : c.Specialist.FullName
    });
}
