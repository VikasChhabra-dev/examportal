using ExamPortal.Api.DTOs.Teacher;
using ExamPortal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Api.Controllers;

[ApiController]
[Route("api/teacher")]
[Authorize(Roles = "Teacher")]
public class TeacherController : ControllerBase
{
    private readonly ITeacherService _teacher;

    public TeacherController(ITeacherService teacher)
    {
        _teacher = teacher;
    }

    private int TeacherId => int.Parse(User.FindFirst("UserId")!.Value);

    [HttpGet("questions")]
    public async Task<IActionResult> GetQuestions() => Ok(await _teacher.GetQuestionsAsync(TeacherId));

    [HttpPost("questions")]
    public async Task<IActionResult> CreateQuestion(CreateQuestionRequestDto dto)
    {
        try { return Ok(await _teacher.CreateQuestionAsync(TeacherId, dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("questions/{questionId}")]
    public async Task<IActionResult> DeleteQuestion(int questionId)
    {
        try { await _teacher.DeleteQuestionAsync(TeacherId, questionId); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("exams")]
    public async Task<IActionResult> GetExams() => Ok(await _teacher.GetExamsAsync(TeacherId));

    [HttpPost("exams")]
    public async Task<IActionResult> CreateExam(CreateExamRequestDto dto)
    {
        try { return Ok(await _teacher.CreateExamAsync(TeacherId, dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("exams/{examId}/publish")]
    public async Task<IActionResult> Publish(int examId)
    {
        try { await _teacher.PublishExamAsync(TeacherId, examId); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("exams/{examId}/topics")]
    public async Task<IActionResult> GetExamTopics(int examId)
    {
        var list = await _teacher.GetExamTopicsAsync(examId, TeacherId);
        return Ok(list);
    }

    [HttpGet("exams/{examId}/questions")]
    public async Task<IActionResult> GetExamQuestions(int examId)
    {
        try { return Ok(await _teacher.GetExamQuestionsAsync(TeacherId, examId)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("exams/{examId}/questions/add-question")]
    public async Task<IActionResult> AddQuestion(int examId, AddRemoveQuestionRequestDto dto)
    {
        try { await _teacher.AddQuestionToExamAsync(TeacherId, examId, dto); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("exams/{examId}/questions/remove-question")]
    public async Task<IActionResult> RemoveQuestion(int examId, AddRemoveQuestionRequestDto dto)
    {
        try { await _teacher.RemoveQuestionFromExamAsync(TeacherId, examId, dto); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("exams/{examId}/results")]
    public async Task<IActionResult> Results(int examId)
    {
        try { return Ok(await _teacher.GetExamResultsAsync(TeacherId, examId)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }
}
