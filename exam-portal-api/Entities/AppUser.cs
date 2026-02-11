using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class AppUser
{
    [Key]
    public int UserId { get; set; }

    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";

    // Admin / Teacher / Student
    public string Role { get; set; } = "Student";

    public bool IsActive { get; set; } = true;

    // Student specific
    public int? ClassId { get; set; }
    public SchoolClass? Class { get; set; }

    // Teacher specific (optional)
    public string? TeacherCode { get; set; }

    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;
}
