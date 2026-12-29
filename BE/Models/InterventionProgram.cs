namespace BE.Models;

// Chương trình can thiệp
public class InterventionProgram
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string AgeRange { get; set; } = "";
    public string Description { get; set; } = "";
    public string Duration { get; set; } = ""; // thời lượng khóa
    public string Schedule { get; set; } = ""; // lịch học
    public string Goals { get; set; } = "";    // mục tiêu, mỗi dòng một ý
    public string Signs { get; set; } = "";      // trẻ nào nên tham gia, mỗi dòng một ý
    public string Stages { get; set; } = "";     // lộ trình, mỗi dòng: Tên giai đoạn: mô tả
    public string Activities { get; set; } = ""; // hoạt động trong một buổi
    public string ParentRole { get; set; } = ""; // gia đình phối hợp
}
