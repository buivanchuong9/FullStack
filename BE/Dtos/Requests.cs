// Dữ liệu FE gửi lên
using System.ComponentModel.DataAnnotations;

namespace BE.Dtos;

public class LoginRequest
{
    [Required(ErrorMessage = "Email không được để trống"), EmailAddress(ErrorMessage = "Email không đúng định dạng, ví dụ ten@gmail.com")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "Mật khẩu không được để trống")] public string Password { get; set; } = "";
}

public class RegisterRequest
{
    [Required(ErrorMessage = "Họ tên không được để trống")] public string FullName { get; set; } = "";
    [Required(ErrorMessage = "Email không được để trống"), EmailAddress(ErrorMessage = "Email không đúng định dạng, ví dụ ten@gmail.com")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "Mật khẩu không được để trống"), MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")] public string Password { get; set; } = "";
    public string Phone { get; set; } = "";
}

public class CreateUserRequest : RegisterRequest
{
    [Required(ErrorMessage = "Vai trò không được để trống")] public string Role { get; set; } = "";
}

public class ProgramRequest
{
    [Required(ErrorMessage = "Tên chương trình không được để trống")] public string Name { get; set; } = "";
    public string AgeRange { get; set; } = "";
    public string Description { get; set; } = "";
    public string Duration { get; set; } = "";
    public string Schedule { get; set; } = "";
    public string Goals { get; set; } = "";
    public string Signs { get; set; } = "";
    public string Stages { get; set; } = "";
    public string Activities { get; set; } = "";
    public string ParentRole { get; set; } = "";
}

public class ChildRequest
{
    [Required(ErrorMessage = "Họ tên không được để trống")] public string FullName { get; set; } = "";
    [Required(ErrorMessage = "Ngày sinh không được để trống")] public DateOnly? BirthDate { get; set; }
    [Required(ErrorMessage = "Giới tính không được để trống")] public string Gender { get; set; } = "";
    public string Note { get; set; } = "";
    public string Address { get; set; } = "";
}

// đánh giá ban đầu và mục tiêu: chỉ người có chuyên môn điền, sau khi khám trẻ
public class AssessmentRequest
{
    [Required(ErrorMessage = "Đánh giá ban đầu không được để trống")] public string Diagnosis { get; set; } = "";
    [Required(ErrorMessage = "Mục tiêu can thiệp không được để trống")] public string Goal { get; set; } = "";
}

public class AssignRequest
{
    public int? SpecialistId { get; set; }
}

public class AppointmentRequest
{
    [Required(ErrorMessage = "Hồ sơ trẻ không được để trống")] public int? ChildId { get; set; }
    [Required(ErrorMessage = "Thời gian hẹn không được để trống")] public DateTime? Time { get; set; }
    [Required(ErrorMessage = "Loại lịch không được để trống")] public string Type { get; set; } = "";
    public string Note { get; set; } = "";
    public int? SpecialistId { get; set; } // bác sĩ phụ huynh muốn đăng ký, để trống thì trung tâm xếp
}

public class UpdateAppointmentRequest
{
    [Required(ErrorMessage = "Trạng thái không được để trống")] public string Status { get; set; } = "";
    public int? SpecialistId { get; set; }
}

public class SessionRequest
{
    [Required(ErrorMessage = "Hồ sơ trẻ không được để trống")] public int? ChildId { get; set; }
    [Required(ErrorMessage = "Ngày học không được để trống")] public DateOnly? Date { get; set; }
    [Required(ErrorMessage = "Nội dung buổi học không được để trống")] public string Content { get; set; } = "";
    public string Comment { get; set; } = "";
    public string Homework { get; set; } = "";
    [Range(1, 10, ErrorMessage = "Điểm nghe hiểu phải từ 1 đến 10")] public int Listening { get; set; }
    [Range(1, 10, ErrorMessage = "Điểm phát âm phải từ 1 đến 10")] public int Pronunciation { get; set; }
    [Range(1, 10, ErrorMessage = "Điểm vốn từ phải từ 1 đến 10")] public int Vocabulary { get; set; }
    [Range(1, 10, ErrorMessage = "Điểm giao tiếp phải từ 1 đến 10")] public int Communication { get; set; }
}

public class ProfileRequest
{
    [Required(ErrorMessage = "Họ tên không được để trống")] public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
}

public class UpdateUserRequest : ProfileRequest
{
    // để trống nghĩa là giữ mật khẩu cũ
    public string? NewPassword { get; set; }
}

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Mật khẩu cũ không được để trống")] public string OldPassword { get; set; } = "";
    [Required(ErrorMessage = "Mật khẩu mới không được để trống"), MinLength(6, ErrorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự")] public string NewPassword { get; set; } = "";
}

public class SpecialistRequest
{
    public string Title { get; set; } = "";
    public string Specialty { get; set; } = "";
    public string Degree { get; set; } = "";
    [Range(0, 60, ErrorMessage = "Số năm kinh nghiệm phải từ 0 đến 60")] public int Experience { get; set; }
    public string Bio { get; set; } = "";
    public string PhotoUrl { get; set; } = "";
}

public class StatusRequest
{
    [Required(ErrorMessage = "Trạng thái không được để trống")] public string Status { get; set; } = "";
}
