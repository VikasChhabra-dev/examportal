using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class ExamQuestion
{
    [Key]
    public int ExamQuestionId { get; set; }

    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;

    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;
}
