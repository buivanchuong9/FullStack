// Dữ liệu FE gửi lên
using System.ComponentModel.DataAnnotations;

namespace BE.Dtos;

public class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class RegisterRequest
{
    [Required] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
    public string Phone { get; set; } = "";
}

public class CreateUserRequest : RegisterRequest
{
    [Required] public string Role { get; set; } = "";
}

public class ProgramRequest
{
    [Required] public string Name { get; set; } = "";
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
    [Required] public string FullName { get; set; } = "";
    [Required] public DateOnly? BirthDate { get; set; }
    [Required] public string Gender { get; set; } = "";
    public string Note { get; set; } = "";
    public string Address { get; set; } = "";
    public string Diagnosis { get; set; } = "";
    public string Goal { get; set; } = "";
}

public class AssignRequest
{
    public int? SpecialistId { get; set; }
}

public class AppointmentRequest
{
    [Required] public int? ChildId { get; set; }
    [Required] public DateTime? Time { get; set; }
    [Required] public string Type { get; set; } = "";
    public string Note { get; set; } = "";
}

public class UpdateAppointmentRequest
{
    [Required] public string Status { get; set; } = "";
    public int? SpecialistId { get; set; }
}

public class SessionRequest
{
    [Required] public int? ChildId { get; set; }
    [Required] public DateOnly? Date { get; set; }
    [Required] public string Content { get; set; } = "";
    public string Comment { get; set; } = "";
    public string Homework { get; set; } = "";
    [Range(1, 10)] public int Listening { get; set; }
    [Range(1, 10)] public int Pronunciation { get; set; }
    [Range(1, 10)] public int Vocabulary { get; set; }
    [Range(1, 10)] public int Communication { get; set; }
}

public class ProfileRequest
{
    [Required] public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
}

public class UpdateUserRequest : ProfileRequest
{
    // để trống nghĩa là giữ mật khẩu cũ
    public string? NewPassword { get; set; }
}

public class ChangePasswordRequest
{
    [Required] public string OldPassword { get; set; } = "";
    [Required, MinLength(6)] public string NewPassword { get; set; } = "";
}

public class SpecialistRequest
{
    public string Title { get; set; } = "";
    public string Specialty { get; set; } = "";
    public string Degree { get; set; } = "";
    [Range(0, 60)] public int Experience { get; set; }
    public string Bio { get; set; } = "";
    public string PhotoUrl { get; set; } = "";
}

public class StatusRequest
{
    [Required] public string Status { get; set; } = "";
}
