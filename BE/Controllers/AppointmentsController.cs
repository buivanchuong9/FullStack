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
        if (User.IsInRole(Roles.Specialist)) query = query.Where(a => a.SpecialistId == UserId && a.Status != AppointmentStatus.Pending);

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
            SpecialistName = a.Specialist == null ? null : a.Specialist.FullName,
            ChildSpecialistId = a.Child.SpecialistId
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
            return Error(403, "Bạn chỉ đặt lịch được cho con của mình");
        var invalid = CheckTime(request.Time!.Value) ?? CheckType(child, request.Type) ?? CheckDuplicate(child.Id, request);
        if (invalid != null) return invalid;

        // đây mới là bác sĩ phụ huynh đề nghị, admin duyệt mới chính thức
        var specialistId = child.SpecialistId ?? request.SpecialistId;
        if (specialistId != null)
        {
            if (!_db.Users.Any(u => u.Id == specialistId && u.Role == Roles.Specialist))
                return Error(404, "Bác sĩ không tồn tại");
            if (_db.Appointments.Any(a => a.SpecialistId == specialistId && a.Time == request.Time
                    && a.Status == AppointmentStatus.Confirmed))
                return Error(409, "Bác sĩ đã có lịch vào giờ này, hãy chọn giờ khác");
        }

        var appointment = new Appointment
        {
            SpecialistId = specialistId,
            ChildId = child.Id,
            Time = DateTime.SpecifyKind(request.Time!.Value, DateTimeKind.Unspecified),
            Type = request.Type,
            Note = request.Note
        };
        _db.Appointments.Add(appointment);
        _db.SaveChanges();
        return Ok(new { appointment.Id });
    }

    // giờ nhận lịch, FE (BookingForm) hiển thị đúng danh sách này
    private static readonly int[] Hours = { 8, 9, 10, 14, 15, 16, 17 };

    private ObjectResult? CheckTime(DateTime time)
    {
        if (time.Date <= DateTime.Today) return Error(400, "Chỉ đặt được lịch từ ngày mai trở đi");
        if (time.Date > DateTime.Today.AddMonths(2)) return Error(400, "Chỉ đặt trước tối đa 2 tháng");
        if (time.DayOfWeek == DayOfWeek.Sunday) return Error(400, "Trung tâm nghỉ chủ nhật");
        if (time.Minute != 0 || !Hours.Contains(time.Hour)) return Error(400, "Giờ hẹn nằm ngoài khung giờ làm việc");
        return null;
    }

    private ObjectResult? CheckType(Child child, string type)
    {
        if (type is not ("Đánh giá" or "Tư vấn")) return Error(400, "Loại lịch chỉ có Đánh giá hoặc Tư vấn");
        if (type == "Tư vấn" && child.Diagnosis == "")
            return Error(409, "Bé chưa được đánh giá, hãy đặt lịch Đánh giá trước");
        return null;
    }

    private ObjectResult? CheckDuplicate(int childId, AppointmentRequest request)
    {
        var open = _db.Appointments.Where(a => a.ChildId == childId && a.Time > DateTime.Now
            && (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Confirmed));

        if (open.Any(a => a.Type == request.Type))
            return Error(409, $"Bé đang có một lịch {request.Type.ToLower()} chưa diễn ra, hãy hủy lịch cũ nếu muốn đổi giờ");
        if (open.Any(a => a.Time == request.Time))
            return Error(409, "Bé đã có lịch khác vào đúng giờ này");
        return null;
    }

    // Admin xác nhận và phân công bác sĩ
    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Update(int id, UpdateAppointmentRequest request)
    {
        var appointment = _db.Appointments.Find(id);
        if (appointment == null) return Error(404, "Không tìm thấy lịch hẹn");

        // lịch đã kết thúc thì không sửa nữa, muốn hẹn lại thì đặt lịch mới
        if (appointment.Status is AppointmentStatus.Done or AppointmentStatus.Cancelled)
            return Error(409, $"Lịch đã ở trạng thái \"{appointment.Status}\", không thay đổi được nữa");

        string[] statuses = { AppointmentStatus.Pending, AppointmentStatus.Confirmed, AppointmentStatus.Done, AppointmentStatus.Cancelled };
        if (!statuses.Contains(request.Status))
            return Error(400, "Trạng thái không hợp lệ");
        if (request.SpecialistId != null &&
            !_db.Users.Any(u => u.Id == request.SpecialistId && u.Role == Roles.Specialist))
            return Error(404, "Bác sĩ không tồn tại");

        if (request.Status is AppointmentStatus.Confirmed or AppointmentStatus.Done && request.SpecialistId == null)
            return Error(400, "Hãy phân công bác sĩ trước khi xác nhận lịch");
        if (request.Status == AppointmentStatus.Done)
        {
            if (appointment.Status != AppointmentStatus.Confirmed)
                return Error(409, "Phải xác nhận lịch trước khi đánh dấu hoàn thành");
            if (appointment.Time > DateTime.Now)
                return Error(409, "Chưa tới giờ hẹn nên chưa thể hoàn thành");
        }
        if (request.Status == AppointmentStatus.Confirmed && request.SpecialistId != null &&
            _db.Appointments.Any(a => a.Id != id && a.SpecialistId == request.SpecialistId && a.Time == appointment.Time
                && a.Status == AppointmentStatus.Confirmed))
            return Error(409, "Bác sĩ này đã được duyệt một lịch khác vào đúng giờ đó, hãy chọn bác sĩ khác");

        appointment.Status = request.Status;
        appointment.SpecialistId = request.SpecialistId;

        // duyệt xong thì bác sĩ được chọn phụ trách bé, mới mở được hồ sơ và ghi đánh giá
        if (request.Status == AppointmentStatus.Confirmed)
            _db.Children.Find(appointment.ChildId)!.SpecialistId = request.SpecialistId;
        _db.SaveChanges();
        return NoContent();
    }

    // Bác sĩ chuyển trạng thái lịch của chính mình (kéo thẻ trên bảng Kanban)
    [HttpPut("{id}/status")]
    [Authorize(Roles = Roles.Specialist)]
    public IActionResult ChangeStatus(int id, StatusRequest request)
    {
        var appointment = _db.Appointments.FirstOrDefault(a => a.Id == id && a.SpecialistId == UserId);
        if (appointment == null) return Error(404, "Không tìm thấy lịch hẹn");

        // chỉ đi tới phía trước, lịch đã hoàn thành hoặc đã hủy thì khóa
        var allowed = appointment.Status switch
        {
            AppointmentStatus.Confirmed => new[] { AppointmentStatus.Done, AppointmentStatus.Cancelled },
            _ => Array.Empty<string>()
        };
        if (!allowed.Contains(request.Status))
            return Error(409, "Không thể chuyển sang trạng thái này");
        if (request.Status == AppointmentStatus.Done && appointment.Time > DateTime.Now)
            return Error(409, "Chưa tới giờ hẹn nên chưa thể hoàn thành");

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
        if (appointment == null) return Error(404, "Không tìm thấy lịch hẹn");
        if (appointment.Status == AppointmentStatus.Done)
            return Error(409, "Lịch đã hoàn thành, không thể hủy");

        appointment.Status = AppointmentStatus.Cancelled;
        _db.SaveChanges();
        return NoContent();
    }
}
