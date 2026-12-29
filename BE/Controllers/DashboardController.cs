using BE.Data;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE.Controllers;

// Số liệu cho trang Tổng quan (mỗi vai trò chỉ thấy dữ liệu của mình)
[Authorize]
public class DashboardController : BaseController
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Get()
    {
        IQueryable<Child> childQuery = _db.Children;
        IQueryable<Appointment> appointmentQuery = _db.Appointments.Include(a => a.Child);
        if (User.IsInRole(Roles.Parent))
        {
            childQuery = childQuery.Where(c => c.ParentId == UserId);
            appointmentQuery = appointmentQuery.Where(a => a.Child!.ParentId == UserId);
        }
        if (User.IsInRole(Roles.Specialist))
        {
            childQuery = childQuery.Where(c => c.SpecialistId == UserId);
            appointmentQuery = appointmentQuery.Where(a => a.SpecialistId == UserId);
        }

        var children = childQuery.ToList();
        var childIds = children.Select(c => c.Id).ToList();
        var sessions = _db.Sessions.Where(s => childIds.Contains(s.ChildId)).ToList();
        var appointments = appointmentQuery.ToList();

        // 6 tháng gần nhất
        var thisMonth = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1);
        var sessionsByMonth = Enumerable.Range(0, 6)
            .Select(i => thisMonth.AddMonths(i - 5))
            .Select(month => new
            {
                label = $"T{month.Month}/{month.Year}",
                count = sessions.Count(s => s.Date.Year == month.Year && s.Date.Month == month.Month)
            });

        string[] statuses = { AppointmentStatus.Pending, AppointmentStatus.Confirmed, AppointmentStatus.Done, AppointmentStatus.Cancelled };

        var childSkills = children
            .Select(c => new { child = c, list = sessions.Where(s => s.ChildId == c.Id).ToList() })
            .Where(x => x.list.Count > 0)
            .Select(x => new
            {
                name = x.child.FullName,
                listening = Math.Round(x.list.Average(s => s.Listening), 1),
                pronunciation = Math.Round(x.list.Average(s => s.Pronunciation), 1),
                vocabulary = Math.Round(x.list.Average(s => s.Vocabulary), 1),
                communication = Math.Round(x.list.Average(s => s.Communication), 1)
            });

        var upcoming = appointments
            .Where(a => a.Time >= DateTime.Now &&
                        (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Confirmed))
            .OrderBy(a => a.Time)
            .ToList();

        return Ok(new
        {
            childCount = children.Count,
            sessionCount = sessions.Count,
            upcomingCount = upcoming.Count,
            averageScore = sessions.Count == 0 ? 0 : Math.Round(sessions.Average(s => s.Score), 1),
            sessionsByMonth,
            appointmentsByStatus = statuses.Select(s => new { label = s, count = appointments.Count(a => a.Status == s) }),
            childrenByAge = new[]
            {
                new { label = "Dưới 3 tuổi", count = children.Count(c => Age(c) < 3) },
                new { label = "3 tuổi", count = children.Count(c => Age(c) == 3) },
                new { label = "4 tuổi", count = children.Count(c => Age(c) == 4) },
                new { label = "Từ 5 tuổi", count = children.Count(c => Age(c) >= 5) }
            },
            childSkills,
            upcoming = upcoming.Take(5).Select(a => new { a.Id, a.Time, a.Type, a.Status, childName = a.Child!.FullName })
        });
    }

    private static int Age(Child child)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - child.BirthDate.Year;
        return child.BirthDate > today.AddYears(-age) ? age - 1 : age;
    }
}
