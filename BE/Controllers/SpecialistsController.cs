using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

// Hồ sơ giới thiệu bác sĩ (ai cũng xem được, không trả về email, số điện thoại)
public class SpecialistsController : BaseController
{
    private readonly AppDbContext _db;

    public SpecialistsController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult GetAll() =>
        Ok(Profiles(_db.Users.Where(u => u.Role == Roles.Specialist)).ToList());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var profile = Profiles(_db.Users.Where(u => u.Id == id && u.Role == Roles.Specialist)).FirstOrDefault();
        return profile == null ? Error(404, "Không tìm thấy bác sĩ") : Ok(profile);
    }

    // Tải ảnh chân dung lên, trả về đường dẫn để lưu vào hồ sơ
    [HttpPost("photo")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Specialist)]
    public IActionResult UploadPhoto(IFormFile? file, [FromServices] IWebHostEnvironment env)
    {
        if (file == null || file.Length == 0) return Error(400, "Chưa chọn ảnh hoặc file rỗng");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp"))
            return Error(415, $"Chỉ nhận ảnh JPG, PNG, WEBP (file bạn chọn có đuôi '{extension}')");
        if (file.Length > 2 * 1024 * 1024)
            return Error(413, $"Ảnh tối đa 2 MB (file bạn chọn {file.Length / 1024.0 / 1024:0.0} MB)");
        if (!IsImage(file))
            return Error(415, "Nội dung file không phải ảnh, có thể file bị hỏng hoặc bị đổi đuôi");

        // đặt tên ngẫu nhiên để không trùng và không dùng tên người dùng gửi lên
        var name = Guid.NewGuid().ToString("N") + extension;
        using (var stream = System.IO.File.Create(Path.Combine(env.ContentRootPath, "uploads", name)))
            file.CopyTo(stream);

        return Ok(new { url = "/uploads/" + name });
    }

    // xem vài byte đầu để chắc đây là ảnh thật, không chỉ là file đổi đuôi
    private static bool IsImage(IFormFile file)
    {
        var head = new byte[12];
        using var stream = file.OpenReadStream();
        if (stream.ReadAtLeast(head, head.Length, false) < head.Length) return false;

        return head.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })          // JPG
            || head.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 })    // PNG
            || (head.AsSpan(0, 4).SequenceEqual("RIFF"u8) && head.AsSpan(8).SequenceEqual("WEBP"u8));
    }

    // Admin sửa hồ sơ của mọi bác sĩ, bác sĩ chỉ sửa của mình
    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Admin + "," + Roles.Specialist)]
    public IActionResult Update(int id, SpecialistRequest request)
    {
        if (User.IsInRole(Roles.Specialist) && id != UserId) return Error(403, "Bạn không có quyền với bác sĩ này");

        var user = _db.Users.FirstOrDefault(u => u.Id == id && u.Role == Roles.Specialist);
        if (user == null) return Error(404, "Không tìm thấy bác sĩ");

        user.Title = request.Title;
        user.Specialty = request.Specialty;
        user.Degree = request.Degree;
        user.Experience = request.Experience;
        user.Bio = request.Bio;
        user.PhotoUrl = request.PhotoUrl;
        _db.SaveChanges();
        return NoContent();
    }

    private static IQueryable<object> Profiles(IQueryable<User> query) => query
        .OrderBy(u => u.Id)
        .Select(u => new { u.Id, u.FullName, u.Title, u.Specialty, u.Degree, u.Experience, u.Bio, u.PhotoUrl });
}
