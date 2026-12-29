using BE.Models;
using Microsoft.AspNetCore.Identity;

namespace BE.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Users.Any()) return;

        // Tài khoản mẫu, mật khẩu đều là 123456
        var parent = CreateUser("Phụ huynh Mẫu", "phuhuynh@gmail.com", Roles.Parent);
        var specialist = CreateUser("Phạm Thu Hà", "chuyengia@gmail.com", Roles.Specialist);
        var admin = CreateUser("Quản trị viên", "admin@gmail.com", Roles.Admin);
        db.Users.AddRange(parent, specialist, admin);

        db.Programs.AddRange(
            new InterventionProgram
            {
                Name = "Đánh giá ngôn ngữ ban đầu", AgeRange = "12 tháng - 7 tuổi",
                Description = "Buổi khám và đánh giá khả năng nghe hiểu, diễn đạt, phát âm và giao tiếp của trẻ, trước khi chọn chương trình can thiệp.",
                Duration = "1 buổi", Schedule = "60 - 90 phút, đặt lịch trước",
                Goals = "Biết mức phát triển ngôn ngữ hiện tại của trẻ\nXác định kỹ năng cần hỗ trợ\nCó kế hoạch và mục tiêu cụ thể cho gia đình"
            },
            new InterventionProgram
            {
                Name = "Can thiệp sớm", AgeRange = "18 - 36 tháng",
                Description = "Kích thích giao tiếp, bắt chước âm thanh và cử chỉ qua hoạt động chơi.",
                Duration = "3 tháng", Schedule = "3 buổi/tuần, 45 phút/buổi",
                Goals = "Biết nhìn và phản ứng khi được gọi tên\nBắt chước âm thanh, cử chỉ\nNói được các từ đơn quen thuộc"
            },
            new InterventionProgram
            {
                Name = "Trị liệu ngôn ngữ cá nhân", AgeRange = "3 - 6 tuổi",
                Description = "Học 1 - 1 với bác sĩ: phát âm, vốn từ, đặt câu.",
                Duration = "6 tháng", Schedule = "2 buổi/tuần, 60 phút/buổi",
                Goals = "Phát âm rõ hơn\nMở rộng vốn từ theo chủ đề\nĐặt được câu 3 - 5 từ"
            },
            new InterventionProgram
            {
                Name = "Nhóm kỹ năng giao tiếp", AgeRange = "4 - 7 tuổi",
                Description = "Học theo nhóm nhỏ để luyện hội thoại và tương tác xã hội.",
                Duration = "4 tháng", Schedule = "1 buổi/tuần, 90 phút/buổi",
                Goals = "Biết chờ đến lượt khi nói chuyện\nHỏi và trả lời bạn bè\nTự tin tham gia hoạt động nhóm"
            });

        SetPrograms(db);

        // Thêm phụ huynh và bác sĩ để các màn hình có dữ liệu xem thử
        var parent2 = CreateUser("Nguyễn Thị Hoa", "hoa@gmail.com", Roles.Parent);
        var parent3 = CreateUser("Trần Văn Minh", "minh@gmail.com", Roles.Parent);
        var specialist2 = CreateUser("Lê Thu Trang", "trang@gmail.com", Roles.Specialist);
        parent.Phone = "0900000001";
        parent2.Phone = "0900000002";
        parent3.Phone = "0900000003";
        db.Users.AddRange(parent2, parent3, specialist2);

        var na = CreateChild("Bé Na", new DateOnly(2023, 5, 10), "Nữ", "Nói được vài từ đơn", parent, specialist);
        var bin = CreateChild("Gia Bảo", new DateOnly(2022, 2, 18), "Nam", "Phát âm chưa rõ, ngại giao tiếp", parent2, specialist);
        var mit = CreateChild("Minh Anh", new DateOnly(2024, 1, 5), "Nữ", "Chưa nói được từ có nghĩa", parent3, specialist2);
        var tom = CreateChild("Đức Huy", new DateOnly(2021, 9, 22), "Nam", "Khó đặt câu dài", parent3, null);
        SetDetail(na, "Cầu Giấy, Hà Nội", "Chậm nói đơn thuần, vốn từ dưới 20 từ", "Nói được cụm 2 từ sau 3 tháng");
        SetDetail(bin, "Đống Đa, Hà Nội", "Khó khăn phát âm, ngại nói với người lạ", "Phát âm rõ và chủ động chào hỏi");
        SetDetail(mit, "Thanh Xuân, Hà Nội", "Chưa có từ có nghĩa, ít giao tiếp mắt", "Phản ứng khi gọi tên, nói được từ đơn");
        SetDetail(tom, "Hà Đông, Hà Nội", "Câu ngắn, sắp xếp ý chưa mạch lạc", "Kể lại được câu chuyện ngắn");
        SetProfile(specialist, "Bác sĩ âm ngữ trị liệu", "Trẻ chậm nói, rối loạn phát âm", 6,
            "Bác sĩ chuyên ngành Phục hồi chức năng\nChứng chỉ Âm ngữ trị liệu nhi khoa",
            "Ưu tiên học qua chơi để con hứng thú và chủ động giao tiếp. Sau mỗi buổi đều hướng dẫn phụ huynh cách luyện cùng con ở nhà.");
        SetProfile(specialist2, "Bác sĩ can thiệp sớm", "Can thiệp sớm cho trẻ dưới 3 tuổi", 9,
            "Bác sĩ chuyên ngành Nhi khoa\nThạc sĩ Giáo dục đặc biệt\nChứng chỉ Can thiệp sớm",
            "Tập trung vào giai đoạn vàng trước 3 tuổi, phối hợp chặt chẽ với gia đình để con được luyện tập hằng ngày.");
        db.Children.AddRange(na, bin, mit, tom);

        // Các buổi học cách nhau 1 tuần, điểm tăng dần
        AddSessions(db, na, specialist, new[] { 4, 5, 5, 6, 7, 7 });
        AddSessions(db, bin, specialist, new[] { 5, 6, 6, 8 });
        AddSessions(db, mit, specialist2, new[] { 3, 4 });

        var today = DateTime.Today;
        db.Appointments.AddRange(
            new Appointment { Child = tom, Time = today.AddDays(3).AddHours(9), Type = "Đánh giá", Note = "Đánh giá lần đầu" },
            new Appointment { Child = na, Specialist = specialist, Time = today.AddDays(5).AddHours(14), Type = "Tư vấn", Note = "Hỏi cách luyện tại nhà", Status = AppointmentStatus.Confirmed },
            new Appointment { Child = mit, Specialist = specialist2, Time = today.AddDays(7).AddHours(10), Type = "Tư vấn", Status = AppointmentStatus.Confirmed },
            new Appointment { Child = bin, Specialist = specialist, Time = today.AddDays(-20).AddHours(8), Type = "Đánh giá", Status = AppointmentStatus.Done },
            new Appointment { Child = na, Time = today.AddDays(-9).AddHours(15), Type = "Tư vấn", Note = "Gia đình bận", Status = AppointmentStatus.Cancelled });

        AddMoreData(db, specialist, specialist2);

        db.SaveChanges();
    }

    // Thêm nhiều phụ huynh, trẻ, buổi học, lịch hẹn để bảng và biểu đồ nhìn rõ hơn
    private static void AddMoreData(AppDbContext db, User ha, User trang)
    {
        var nam = CreateUser("Hoàng Đức Nam", "nam@gmail.com", Roles.Specialist);
        SetProfile(nam, "Chuyên viên âm ngữ trị liệu", "Kỹ năng giao tiếp theo nhóm", 4,
            "Cử nhân Giáo dục đặc biệt\nChứng chỉ Âm ngữ trị liệu",
            "Giúp trẻ tự tin trò chuyện qua trò chơi nhóm và đóng vai.");
        db.Users.Add(nam);

        // tên trẻ, giới tính, tuổi (tháng), tên phụ huynh, email, quận, tình trạng
        var list = new (string Name, string Gender, int Months, string Parent, string Email, string District, string Note)[]
        {
            ("Khánh Vy", "Nữ", 30, "Đỗ Thị Lan", "lan@gmail.com", "Ba Đình", "Ít bắt chước âm thanh"),
            ("Tuấn Kiệt", "Nam", 48, "Vũ Văn Hùng", "hung@gmail.com", "Hoàng Mai", "Phát âm ngọng nhiều âm"),
            ("Bảo Ngọc", "Nữ", 40, "Bùi Thị Mai", "mai@gmail.com", "Long Biên", "Vốn từ ít so với tuổi"),
            ("Hải Đăng", "Nam", 26, "Ngô Quang Dũng", "dung@gmail.com", "Tây Hồ", "Chưa ghép được 2 từ"),
            ("Phương Linh", "Nữ", 60, "Đặng Thị Thu", "thu@gmail.com", "Cầu Giấy", "Ngại nói trước đông người"),
            ("Quang Anh", "Nam", 52, "Lý Văn Sơn", "son@gmail.com", "Đống Đa", "Khó kể lại sự việc"),
            ("Thảo My", "Nữ", 34, "Phan Thị Yến", "yen@gmail.com", "Hai Bà Trưng", "Ít phản ứng khi gọi tên"),
            ("Minh Khang", "Nam", 45, "Trịnh Văn Long", "long@gmail.com", "Thanh Trì", "Câu nói còn ngắn")
        };

        var specialists = new[] { ha, trang, nam };
        var today = DateTime.Today;

        for (int i = 0; i < list.Length; i++)
        {
            var item = list[i];
            var parent = CreateUser(item.Parent, item.Email, Roles.Parent);
            parent.Phone = $"09000001{i:00}";
            var specialist = specialists[i % specialists.Length];
            var birthDate = DateOnly.FromDateTime(today.AddMonths(-item.Months));
            var child = CreateChild(item.Name, birthDate, item.Gender, item.Note, parent, specialist);
            SetDetail(child, item.District + ", Hà Nội", item.Note, "Giao tiếp chủ động hơn sau 3 tháng");
            db.Children.Add(child);

            // mỗi trẻ 3 đến 6 buổi, điểm tăng dần
            var scores = Enumerable.Range(0, 3 + i % 4).Select(n => 4 + (n + i % 3) / 2 + n / 2).ToArray();
            AddSessions(db, child, specialist, scores);

            db.Appointments.AddRange(
                new Appointment { Child = child, Specialist = specialist, Time = today.AddDays(-30 + i).AddHours(8 + i), Type = "Đánh giá", Status = AppointmentStatus.Done },
                new Appointment
                {
                    Child = child, Specialist = specialist, Time = today.AddDays(1 + i).AddHours(9 + i % 7), Type = "Tư vấn",
                    Status = i % 2 == 0 ? AppointmentStatus.Confirmed : AppointmentStatus.Pending
                });
        }
    }

    private static Child CreateChild(string name, DateOnly birthDate, string gender, string note, User parent, User? specialist) =>
        new() { FullName = name, BirthDate = birthDate, Gender = gender, Note = note, Parent = parent, Specialist = specialist };

    private static void SetProfile(User user, string title, string specialty, int years, string degree, string bio)
    {
        user.Title = title;
        user.Specialty = specialty;
        user.Experience = years;
        user.Degree = degree;
        user.Bio = bio;
    }

    // Nội dung giới thiệu chi tiết của từng chương trình
    private static void SetPrograms(AppDbContext db)
    {
        var programs = db.Programs.Local.ToList();

        SetContent(programs[0],
            "Trẻ 12 tháng chưa bập bẹ hoặc chưa biết chỉ tay\nTrẻ 18 tháng nói được rất ít từ\nTrẻ 2 tuổi chưa ghép được 2 từ\nTrẻ mất đi từ hoặc kỹ năng đã từng có",
            "Trao đổi với phụ huynh: Tìm hiểu quá trình phát triển, thói quen sinh hoạt và mối lo của gia đình\nQuan sát khi chơi: Xem cách trẻ tương tác, chú ý và dùng cử chỉ\nKiểm tra kỹ năng: Đánh giá nghe hiểu, vốn từ, phát âm, giao tiếp\nTư vấn kết quả: Giải thích kết quả, đề xuất chương trình và mục tiêu",
            "Chơi cùng đồ vật quen thuộc\nGọi tên, chỉ tranh theo yêu cầu\nBắt chước âm thanh và động tác",
            "Mang theo hồ sơ khám trước đó (nếu có), nhất là kết quả kiểm tra thính lực\nGhi lại những từ con đang nói được\nCho con ngủ đủ, ăn nhẹ trước buổi đánh giá");

        SetContent(programs[1],
            "Trẻ chậm bập bẹ, ít phát âm\nTrẻ ít nhìn vào mắt, ít phản ứng khi được gọi\nTrẻ dùng tay kéo người lớn thay vì nói",
            "Làm quen: Tạo sự tin tưởng, tìm đồ chơi trẻ thích\nTăng tương tác: Tập trung chú ý, chơi luân phiên, bắt chước\nRa từ: Tập âm thanh, từ đơn gắn với nhu cầu hằng ngày\nMở rộng: Ghép 2 từ, dùng từ để yêu cầu",
            "Chơi có hướng dẫn theo sở thích của trẻ\nHát, đọc đồng dao kèm động tác\nTập yêu cầu bằng cử chỉ và lời nói",
            "Chơi cùng con ít nhất 15 - 20 phút mỗi ngày\nHạn chế cho con xem điện thoại, tivi\nNói chậm, câu ngắn, chờ con đáp lại");

        SetContent(programs[2],
            "Trẻ phát âm chưa rõ, người ngoài khó hiểu\nTrẻ vốn từ ít so với tuổi\nTrẻ chỉ nói câu rất ngắn, khó kể lại sự việc",
            "Đánh giá âm lời nói: Xác định âm trẻ còn sai hoặc thiếu\nLuyện vận động miệng và nghe phân biệt: Chuẩn bị để phát âm đúng\nLuyện âm và mở rộng từ: Từ âm đơn đến từ, cụm từ\nLuyện câu và hội thoại: Đặt câu, hỏi đáp, kể chuyện",
            "Ôn bài tập tuần trước\nLuyện phát âm qua tranh và trò chơi\nKể chuyện, đóng vai tình huống hằng ngày",
            "Làm bài tập về nhà bác sĩ giao\nĐọc sách cùng con mỗi tối\nKhen khi con cố gắng, không chê hay bắt nói lại nhiều lần");

        SetContent(programs[3],
            "Trẻ đã nói được câu nhưng ngại nói với bạn\nTrẻ khó chờ đến lượt, hay nói chen\nTrẻ chuẩn bị vào lớp 1",
            "Làm quen nhóm: Chào hỏi, giới thiệu bản thân\nLuật giao tiếp: Lắng nghe, chờ lượt, xin phép\nHợp tác: Cùng hoàn thành trò chơi, nhờ giúp đỡ\nTự tin trình bày: Kể chuyện trước nhóm",
            "Trò chơi tập thể có luật\nĐóng vai: đi chợ, khám bệnh, lớp học\nChia sẻ chuyện trong tuần",
            "Tạo cơ hội cho con chơi với bạn\nHỏi con về buổi học bằng câu hỏi mở\nLàm gương khi chào hỏi, trò chuyện");
    }

    private static void SetContent(InterventionProgram program, string signs, string stages, string activities, string parentRole)
    {
        program.Signs = signs;
        program.Stages = stages;
        program.Activities = activities;
        program.ParentRole = parentRole;
    }

    private static void SetDetail(Child child, string address, string diagnosis, string goal)
    {
        child.Address = address;
        child.Diagnosis = diagnosis;
        child.Goal = goal;
    }

    private static void AddSessions(AppDbContext db, Child child, User specialist, int[] scores)
    {
        string[] contents = { "Làm quen và tạo hứng thú", "Bắt chước âm thanh", "Gọi tên đồ vật quen thuộc",
            "Nghe hiểu yêu cầu đơn giản", "Ghép 2 từ thành cụm", "Hỏi đáp qua tranh" };

        for (int i = 0; i < scores.Length; i++)
        {
            db.Sessions.Add(new LessonSession
            {
                Child = child,
                Specialist = specialist,
                Date = DateOnly.FromDateTime(DateTime.Today.AddDays(-7 * (scores.Length - i))),
                Content = contents[i],
                Comment = scores[i] >= 6 ? "Con hợp tác tốt, chủ động hơn" : "Con còn mất tập trung, cần kiên nhẫn",
                Homework = "Ôn lại 10 phút mỗi tối",
                Score = scores[i],
                Listening = scores[i] + 1,
                Pronunciation = scores[i] - 1,
                Vocabulary = scores[i],
                Communication = scores[i]
            });
        }
    }

    private static User CreateUser(string name, string email, string role)
    {
        var user = new User { FullName = name, Email = email, Role = role };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, "123456");
        return user;
    }
}
