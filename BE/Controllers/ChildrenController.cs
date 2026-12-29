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
        if (child == null) return Error(404, "Không tìm thấy hồ sơ trẻ");
        if (!CanAccess(child)) return Error(403, "Bạn không có quyền với hồ sơ trẻ này");

        return Ok(ToResult(_db.Children.Where(c => c.Id == id)).First());
    }

    [HttpPost]
    [Authorize(Roles = Roles.Parent)]
    public IActionResult Create(ChildRequest request)
    {
        var invalid = CheckBirthDate(request.BirthDate!.Value);
        if (invalid != null) return invalid;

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
        if (child == null) return Error(404, "Không tìm thấy hồ sơ trẻ");
        if (!CanAccess(child)) return Error(403, "Bạn không có quyền với hồ sơ trẻ này");
        var invalid = CheckBirthDate(request.BirthDate!.Value);
        if (invalid != null) return invalid;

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
        if (child == null) return Error(404, "Không tìm thấy hồ sơ trẻ");
        if (request.SpecialistId != null &&
            !_db.Users.Any(u => u.Id == request.SpecialistId && u.Role == Roles.Specialist))
            return Error(404, "Bác sĩ không tồn tại");

        child.SpecialistId = request.SpecialistId;
        _db.SaveChanges();
        return NoContent();
    }

    // Bác sĩ phụ trách (hoặc Admin) ghi kết quả sau buổi đánh giá
    [HttpPut("{id}/assessment")]
    [Authorize(Roles = Roles.Specialist + "," + Roles.Admin)]
    public IActionResult Assess(int id, AssessmentRequest request)
    {
        var child = _db.Children.Find(id);
        if (child == null) return Error(404, "Không tìm thấy hồ sơ trẻ");
        if (!CanAccess(child)) return Error(403, "Trẻ này chưa được phân công cho bạn");

        child.Diagnosis = request.Diagnosis;
        child.Goal = request.Goal;
        _db.SaveChanges();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Parent + "," + Roles.Admin)]
    public IActionResult Delete(int id)
    {
        var child = _db.Children.Find(id);
        if (child == null) return Error(404, "Không tìm thấy hồ sơ trẻ");
        if (!CanAccess(child)) return Error(403, "Bạn không có quyền với hồ sơ trẻ này");

        // Xóa hồ sơ sẽ xóa luôn lịch hẹn và buổi học của trẻ
        _db.Children.Remove(child);
        _db.SaveChanges();
        return NoContent();
    }

    // trung tâm chỉ nhận trẻ em
    private ObjectResult? CheckBirthDate(DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (birthDate > today) return Error(400, "Ngày sinh không được sau ngày hôm nay");
        if (birthDate <= today.AddYears(-13)) return Error(400, "Trung tâm chỉ nhận trẻ từ 12 tuổi trở xuống");
        return null;
    }

    private static void Copy(ChildRequest request, Child child)
    {
        child.FullName = request.FullName;
        child.BirthDate = request.BirthDate!.Value;
        child.Gender = request.Gender;
        child.Note = request.Note;
        child.Address = request.Address;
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
