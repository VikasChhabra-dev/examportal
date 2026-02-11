using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class StudentExamAttemptProgress
{
    [Key]
    public int ProgressId { get; set; }

    public int AttemptId { get; set; }
    public StudentExamAttempt Attempt { get; set; } = null!;

    public string AnswersJson { get; set; } = "[]";

    public int RemainingSeconds { get; set; } = 0;

    public DateTime LastSavedOnUtc { get; set; } = DateTime.UtcNow;
}
