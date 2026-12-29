namespace BE.Models;

// Buổi học (theo dõi tiến độ)
public class LessonSession
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public string Content { get; set; } = "";  // nội dung buổi học
    public string Comment { get; set; } = "";  // nhận xét
    public string Homework { get; set; } = ""; // bài tập về nhà

    // điểm 4 kỹ năng, thang 1 - 10
    public int Listening { get; set; }     // nghe hiểu
    public int Pronunciation { get; set; } // phát âm
    public int Vocabulary { get; set; }    // vốn từ
    public int Communication { get; set; } // giao tiếp
    public int Score { get; set; }         // điểm chung = trung bình 4 kỹ năng

    public int ChildId { get; set; }
    public Child? Child { get; set; }

    public int SpecialistId { get; set; }
    public User? Specialist { get; set; }
}
