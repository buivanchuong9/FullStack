using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[Authorize]
public class AppointmentsController : BaseController
{
    private readonly AppDbContext _db;

    public AppointmentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult GetAll()
    {
        IQueryable<Appointment> query = _db.Appointments;
        if (User.IsInRole(Roles.Parent)) query = query.Where(a => a.Child!.ParentId == UserId);
        if (User.IsInRole(Roles.Specialist)) query = query.Where(a => a.SpecialistId == UserId);

        var result = query.OrderByDescending(a => a.Time).Select(a => new
        {
            a.Id,
            a.Time,
            a.Type,
            a.Note,
            a.Status,
            a.SpecialistId,
            a.ChildId,
            ChildName = a.Child!.FullName,
            ParentName = a.Child.Parent!.FullName,
            ParentPhone = a.Child.Parent.Phone,
            SpecialistName = a.Specialist == null ? null : a.Specialist.FullName
        }).ToList();

        return Ok(result);
    }

    // Phụ huynh đặt lịch cho con
    [HttpPost]
    [Authorize(Roles = Roles.Parent)]
    public IActionResult Create(AppointmentRequest request)
    {
        var child = _db.Children.Find(request.ChildId);
        if (child == null || child.ParentId != UserId)
            return BadRequest(new { message = "Hồ sơ trẻ không hợp lệ" });
        if (request.Time <= DateTime.Now)
            return BadRequest(new { message = "Thời gian hẹn phải ở tương lai" });

        var appointment = new Appointment
        {
            ChildId = child.Id,
            Time = DateTime.SpecifyKind(request.Time!.Value, DateTimeKind.Unspecified),
            Type = request.Type,
            Note = request.Note
        };
        _db.Appointments.Add(appointment);
        _db.SaveChanges();
        return Ok(new { appointment.Id });
    }

    // Admin xác nhận và phân công bác sĩ
    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Update(int id, UpdateAppointmentRequest request)
    {
        var appointment = _db.Appointments.Find(id);
        if (appointment == null) return NotFound();

        string[] statuses = { AppointmentStatus.Pending, AppointmentStatus.Confirmed, AppointmentStatus.Done, AppointmentStatus.Cancelled };
        if (!statuses.Contains(request.Status))
            return BadRequest(new { message = "Trạng thái không hợp lệ" });
        if (request.SpecialistId != null &&
            !_db.Users.Any(u => u.Id == request.SpecialistId && u.Role == Roles.Specialist))
            return BadRequest(new { message = "Bác sĩ không tồn tại" });

        appointment.Status = request.Status;
        appointment.SpecialistId = request.SpecialistId;
        _db.SaveChanges();
        return NoContent();
    }

    // Bác sĩ chuyển trạng thái lịch của chính mình (kéo thẻ trên bảng Kanban)
    [HttpPut("{id}/status")]
    [Authorize(Roles = Roles.Specialist)]
    public IActionResult ChangeStatus(int id, StatusRequest request)
    {
        var appointment = _db.Appointments.FirstOrDefault(a => a.Id == id && a.SpecialistId == UserId);
        if (appointment == null) return NotFound();

        // chỉ đi tới phía trước, lịch đã hoàn thành hoặc đã hủy thì khóa
        var allowed = appointment.Status switch
        {
            AppointmentStatus.Pending => new[] { AppointmentStatus.Confirmed, AppointmentStatus.Cancelled },
            AppointmentStatus.Confirmed => new[] { AppointmentStatus.Done, AppointmentStatus.Cancelled },
            _ => Array.Empty<string>()
        };
        if (!allowed.Contains(request.Status))
            return BadRequest(new { message = "Không thể chuyển sang trạng thái này" });

        // transaction: chỉ khi Commit thì dữ liệu mới được lưu thật, lỗi giữa chừng thì tự rollback
        using var transaction = _db.Database.BeginTransaction();
        appointment.Status = request.Status;
        _db.SaveChanges();

        transaction.Commit();
        return NoContent();
    }

    // Phụ huynh hủy lịch
    [HttpPut("{id}/cancel")]
    [Authorize(Roles = Roles.Parent)]
    public IActionResult Cancel(int id)
    {
        var appointment = _db.Appointments.FirstOrDefault(a => a.Id == id && a.Child!.ParentId == UserId);
        if (appointment == null) return NotFound();
        if (appointment.Status == AppointmentStatus.Done)
            return BadRequest(new { message = "Lịch đã hoàn thành, không thể hủy" });

        appointment.Status = AppointmentStatus.Cancelled;
        _db.SaveChanges();
        return NoContent();
    }
}
