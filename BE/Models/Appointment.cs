namespace BE.Models;

// Lịch đánh giá / tư vấn
public class Appointment
{
    public int Id { get; set; }
    public DateTime Time { get; set; }
    public string Type { get; set; } = "";   // Đánh giá | Tư vấn
    public string Note { get; set; } = "";
    public string Status { get; set; } = AppointmentStatus.Pending;

    public int ChildId { get; set; }
    public Child? Child { get; set; }

    public int? SpecialistId { get; set; }
    public User? Specialist { get; set; }
}

public static class AppointmentStatus
{
    public const string Pending = "Chờ xác nhận";
    public const string Confirmed = "Đã xác nhận";
    public const string Done = "Hoàn thành";
    public const string Cancelled = "Đã hủy";
}
