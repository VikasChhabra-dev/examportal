namespace ExamPortal.Api.DTOs.Auth;

public class LoginResponseDto
{
    public string Token { get; set; } = "";
    public string Role { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public int UserId { get; set; }
}
