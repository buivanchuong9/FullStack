using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

// Tiến độ học tập theo từng buổi
[Authorize]
public class SessionsController : BaseController
{
    private readonly AppDbContext _db;

    public SessionsController(AppDbContext db) => _db = db;

    // GET api/sessions?childId=1
    [HttpGet]
    public IActionResult GetByChild(int childId)
    {
        var child = _db.Children.Find(childId);
        if (child == null) return Error(404, "Không tìm thấy buổi học");
        if (!CanAccess(child)) return Error(403, "Bạn không có quyền với buổi học này");

        var result = _db.Sessions
            .Where(s => s.ChildId == childId)
            .OrderByDescending(s => s.Date).ThenByDescending(s => s.Id)
            .Select(s => new
            {
                s.Id, s.ChildId, s.Date, s.Content, s.Comment, s.Homework, s.Score,
                s.Listening, s.Pronunciation, s.Vocabulary, s.Communication,
                SpecialistName = s.Specialist!.FullName
            })
            .ToList();

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Specialist)]
    public IActionResult Create(SessionRequest request)
    {
        var child = _db.Children.Find(request.ChildId);
        if (child == null) return Error(404, "Không tìm thấy buổi học");
        if (!CanAccess(child)) return Error(403, "Bạn không có quyền với buổi học này");

        var session = new LessonSession { ChildId = child.Id, SpecialistId = UserId };
        Copy(request, session);
        _db.Sessions.Add(session);
        _db.SaveChanges();
        return Ok(new { session.Id });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Specialist)]
    public IActionResult Update(int id, SessionRequest request)
    {
        var session = _db.Sessions.Find(id);
        if (session == null) return Error(404, "Không tìm thấy buổi học");
        if (!CanAccess(_db.Children.Find(session.ChildId)!)) return Error(403, "Bạn không có quyền với buổi học này");

        Copy(request, session);
        _db.SaveChanges();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Specialist)]
    public IActionResult Delete(int id)
    {
        var session = _db.Sessions.Find(id);
        if (session == null) return Error(404, "Không tìm thấy buổi học");
        if (!CanAccess(_db.Children.Find(session.ChildId)!)) return Error(403, "Bạn không có quyền với buổi học này");

        _db.Sessions.Remove(session);
        _db.SaveChanges();
        return NoContent();
    }

    private static void Copy(SessionRequest request, LessonSession session)
    {
        session.Date = request.Date!.Value;
        session.Content = request.Content;
        session.Comment = request.Comment;
        session.Homework = request.Homework;
        session.Listening = request.Listening;
        session.Pronunciation = request.Pronunciation;
        session.Vocabulary = request.Vocabulary;
        session.Communication = request.Communication;
        session.Score = (int)Math.Round(
            (request.Listening + request.Pronunciation + request.Vocabulary + request.Communication) / 4.0,
            MidpointRounding.AwayFromZero);
    }
}
