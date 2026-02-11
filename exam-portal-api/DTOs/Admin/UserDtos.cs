namespace ExamPortal.Api.DTOs.Admin;

public class UserResponseDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public bool IsActive { get; set; }
    public int? ClassId { get; set; }
}

public class CreateTeacherRequestDto
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

public class CreateStudentRequestDto
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public int ClassId { get; set; }
}

public class ResetPasswordRequestDto
{
    public string NewPassword { get; set; } = "";
}
