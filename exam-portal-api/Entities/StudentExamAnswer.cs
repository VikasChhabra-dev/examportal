using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class StudentExamAnswer
{
    [Key]
    public int AnswerId { get; set; }

    public int AttemptId { get; set; }
    public StudentExamAttempt Attempt { get; set; } = null!;

    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;

    public string SelectedOption { get; set; } = ""; // A/B/C/D
    public bool IsCorrect { get; set; } = false;

    public int MarksAwarded { get; set; } = 0;
}
