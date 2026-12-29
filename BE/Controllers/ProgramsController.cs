using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

public class ProgramsController : BaseController
{
    private readonly AppDbContext _db;

    public ProgramsController(AppDbContext db) => _db = db;

    // Ai cũng xem được
    [HttpGet]
    public IActionResult GetAll() => Ok(_db.Programs.OrderBy(p => p.Id).ToList());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var program = _db.Programs.Find(id);
        return program == null ? Error(404, "Không tìm thấy chương trình") : Ok(program);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Create(ProgramRequest request)
    {
        var program = new InterventionProgram();
        Copy(request, program);
        _db.Programs.Add(program);
        _db.SaveChanges();
        return Ok(program);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Update(int id, ProgramRequest request)
    {
        var program = _db.Programs.Find(id);
        if (program == null) return Error(404, "Không tìm thấy chương trình");

        Copy(request, program);
        _db.SaveChanges();
        return Ok(program);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Delete(int id)
    {
        var program = _db.Programs.Find(id);
        if (program == null) return Error(404, "Không tìm thấy chương trình");

        _db.Programs.Remove(program);
        _db.SaveChanges();
        return NoContent();
    }

    private static void Copy(ProgramRequest request, InterventionProgram program)
    {
        program.Name = request.Name;
        program.AgeRange = request.AgeRange;
        program.Description = request.Description;
        program.Duration = request.Duration;
        program.Schedule = request.Schedule;
        program.Goals = request.Goals;
        program.Signs = request.Signs;
        program.Stages = request.Stages;
        program.Activities = request.Activities;
        program.ParentRole = request.ParentRole;
    }
}
