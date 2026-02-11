using ExamPortal.Api.DTOs.Admin;
using ExamPortal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _admin;

    public AdminController(IAdminService admin)
    {
        _admin = admin;
    }

    [HttpGet("classes")]
    public async Task<IActionResult> GetClasses() => Ok(await _admin.GetClassesAsync());

    [HttpPost("classes")]
    public async Task<IActionResult> CreateClass(CreateClassRequestDto dto)
    {
        try { return Ok(await _admin.CreateClassAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("classes/{classId}")]
    public async Task<IActionResult> UpdateClass(int classId, CreateClassRequestDto dto)
    {
        try { return Ok(await _admin.UpdateClassAsync(classId, dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("classes/{classId}")]
    public async Task<IActionResult> DeleteClass(int classId)
    {
        try { await _admin.DeleteClassAsync(classId); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("subjects")]
    public async Task<IActionResult> GetSubjects([FromQuery] int? classId) => Ok(await _admin.GetSubjectsAsync(classId));

    [HttpPost("subjects")]
    public async Task<IActionResult> CreateSubject(CreateSubjectRequestDto dto)
    {
        try { return Ok(await _admin.CreateSubjectAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("subjects/{subjectId}")]
    public async Task<IActionResult> UpdateSubject(int subjectId, CreateSubjectRequestDto dto)
    {
        try { return Ok(await _admin.UpdateSubjectAsync(subjectId, dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("subjects/{subjectId}")]
    public async Task<IActionResult> DeleteSubject(int subjectId)
    {
        try { await _admin.DeleteSubjectAsync(subjectId); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("topics")]
    public async Task<IActionResult> GetTopics([FromQuery] int? subjectId) => Ok(await _admin.GetTopicsAsync(subjectId));

    [HttpPost("topics")]
    public async Task<IActionResult> CreateTopic(CreateTopicRequestDto dto)
    {
        try { return Ok(await _admin.CreateTopicAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("topics/{topicId}")]
    public async Task<IActionResult> UpdateTopic(int topicId, CreateTopicRequestDto dto)
    {
        try { return Ok(await _admin.UpdateTopicAsync(topicId, dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("topics/{topicId}")]
    public async Task<IActionResult> DeleteTopic(int topicId)
    {
        try { await _admin.DeleteTopicAsync(topicId); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("teachers")]
    public async Task<IActionResult> GetTeachers() => Ok(await _admin.GetTeachersAsync());

    [HttpPost("teachers")]
    public async Task<IActionResult> CreateTeacher(CreateTeacherRequestDto dto)
    {
        try { return Ok(await _admin.CreateTeacherAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet("students")]
    public async Task<IActionResult> GetStudents() => Ok(await _admin.GetStudentsAsync());

    [HttpPost("students")]
    public async Task<IActionResult> CreateStudent(CreateStudentRequestDto dto)
    {
        try { return Ok(await _admin.CreateStudentAsync(dto)); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("users/{userId}/reset-password")]
    public async Task<IActionResult> ResetPassword(int userId, ResetPasswordRequestDto dto)
    {
        try { await _admin.ResetPasswordAsync(userId, dto); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("users/{userId}")]
    public async Task<IActionResult> DisableUser(int userId)
    {
        try { await _admin.DisableUserAsync(userId); return Ok(); }
        catch (Exception ex) { return BadRequest(new { message = ex.Message }); }
    }
}
