using ExamPortal.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Api.Controllers;

[ApiController]
[Route("api/lookup")]
[Authorize]
public class LookupController : ControllerBase
{
    private readonly AppDbContext _db;

    public LookupController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("classes")]
    public async Task<IActionResult> Classes()
    {
        var list = await _db.Classes
            .OrderBy(x => x.ClassName)
            .Select(x => new { x.ClassId, x.ClassName })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("subjects")]
    public async Task<IActionResult> Subjects([FromQuery] int classId)
    {
        var list = await _db.Subjects
            .Where(x => x.ClassId == classId)
            .OrderBy(x => x.SubjectName)
            .Select(x => new { x.SubjectId, x.SubjectName, x.ClassId })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("topics")]
    public async Task<IActionResult> Topics([FromQuery] int subjectId)
    {
        var list = await _db.Topics
            .Where(x => x.SubjectId == subjectId)
            .OrderBy(x => x.TopicName)
            .Select(x => new { x.TopicId, x.TopicName, x.SubjectId })
            .ToListAsync();

        return Ok(list);
    }
}
