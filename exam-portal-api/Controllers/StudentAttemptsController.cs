using ExamPortal.Api.DTOs.Student;
using ExamPortal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Api.Controllers;

[ApiController]
[Route("api/student/attempts")]
[Authorize(Roles = "Student")]
public class StudentAttemptsController : ControllerBase
{
    private readonly IStudentService _student;

    public StudentAttemptsController(IStudentService student)
    {
        _student = student;
    }

    private int StudentId => int.Parse(User.FindFirst("UserId")!.Value);

    [HttpGet("{attemptId}/progress")]
    public async Task<IActionResult> GetProgress(int attemptId)
    {
        try { return Ok(await _student.GetAttemptProgressAsync(StudentId, attemptId)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("{attemptId}/progress")]
    public async Task<IActionResult> SaveProgress(int attemptId, SaveAttemptProgressRequestDto dto)
    {
        try { await _student.SaveAttemptProgressAsync(StudentId, attemptId, dto); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }
}
