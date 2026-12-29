namespace BE.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Role { get; set; } = Roles.Parent;

    // Hồ sơ giới thiệu, chỉ dùng cho bác sĩ
    public string Title { get; set; } = "";     // chức danh
    public string Specialty { get; set; } = ""; // chuyên môn chính
    public string Degree { get; set; } = "";    // bằng cấp, mỗi dòng một ý
    public int Experience { get; set; }         // số năm kinh nghiệm
    public string Bio { get; set; } = "";       // lời giới thiệu
    public string PhotoUrl { get; set; } = "";  // ảnh chân dung, để trống thì hiện chữ cái đầu
}
