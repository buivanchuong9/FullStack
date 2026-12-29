using System.Security.Claims;
using BE.Models;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseController : ControllerBase
{
    // Id của người đang đăng nhập (lấy từ token)
    protected int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Admin xem tất cả, phụ huynh xem con mình, bác sĩ xem trẻ được phân công
    protected bool CanAccess(Child child) =>
        User.IsInRole(Roles.Admin) ||
        (User.IsInRole(Roles.Parent) && child.ParentId == UserId) ||
        (User.IsInRole(Roles.Specialist) && child.SpecialistId == UserId);
}
