using ExamPortal.Api.DTOs.Student;
using ExamPortal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Api.Controllers;

[ApiController]
[Route("api/student")]
[Authorize(Roles = "Student")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _student;

    public StudentController(IStudentService student)
    {
        _student = student;
    }

    private int StudentId => int.Parse(User.FindFirst("UserId")!.Value);

    [HttpGet("exams/published")]
    public async Task<IActionResult> Published()
    {
        try { return Ok(await _student.GetPublishedExamsAsync(StudentId)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("exams/{examId}/start")]
    public async Task<IActionResult> Start(int examId)
    {
        try { return Ok(await _student.StartExamAsync(StudentId, examId)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("exams/{examId}/details")]
    public async Task<IActionResult> Details(int examId)
    {
        try { return Ok(await _student.GetExamDetailsAsync(StudentId, examId)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("exams/{examId}/questions")]
    public async Task<IActionResult> Questions(int examId)
    {
        try { return Ok(await _student.GetExamQuestionsAsync(StudentId, examId)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("exams/submit")]
    public async Task<IActionResult> Submit(SubmitExamRequestDto dto)
    {
        try { await _student.SubmitExamAsync(StudentId, dto); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("exams/my-results")]
    public async Task<IActionResult> MyResults()
    {
        try { return Ok(await _student.GetMyResultsAsync(StudentId)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }
}
