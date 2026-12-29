namespace BE.Models;

// Hồ sơ trẻ
public class Child
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public DateOnly BirthDate { get; set; }
    public string Gender { get; set; } = "";
    public string Note { get; set; } = "";      // tình trạng ngôn ngữ
    public string Address { get; set; } = "";
    public string Diagnosis { get; set; } = ""; // kết quả đánh giá ban đầu
    public string Goal { get; set; } = "";      // mục tiêu can thiệp

    public int ParentId { get; set; }
    public User? Parent { get; set; }

    public int? SpecialistId { get; set; } // Admin phân công
    public User? Specialist { get; set; }
}
