using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class Exam
{
    [Key]
    public int ExamId { get; set; }

    public int TeacherId { get; set; }
    public AppUser Teacher { get; set; } = null!;

    public int ClassId { get; set; }
    public int SubjectId { get; set; }

    public string ExamTitle { get; set; } = "";

    public int DurationMinutes { get; set; } = 30;
    public int TotalMarks { get; set; } = 50;

    // Draft / Published
    public string Status { get; set; } = "Draft";

    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;

    public ICollection<ExamTopic> ExamTopics { get; set; } = new List<ExamTopic>();
    public ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
}
