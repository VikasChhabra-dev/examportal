using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class StudentExamAttempt
{
    [Key]
    public int AttemptId { get; set; }

    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;

    public int StudentId { get; set; }
    public AppUser Student { get; set; } = null!;

    public string Status { get; set; } = "InProgress"; // InProgress/Submitted

    public DateTime StartTimeUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EndTimeUtc { get; set; }

    public int RemainingSeconds { get; set; } = 0;

    public int Score { get; set; } = 0;
    public int TotalMarks { get; set; } = 0;

    public ICollection<StudentExamAnswer> Answers { get; set; } = new List<StudentExamAnswer>();
}
