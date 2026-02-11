using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class Question
{
    [Key]
    public int QuestionId { get; set; }

    public int TeacherId { get; set; }
    public AppUser Teacher { get; set; } = null!;

    public int ClassId { get; set; }
    public int SubjectId { get; set; }
    public int TopicId { get; set; }

    public string QuestionText { get; set; } = "";

    public string OptionA { get; set; } = "";
    public string OptionB { get; set; } = "";
    public string OptionC { get; set; } = "";
    public string OptionD { get; set; } = "";

    // A/B/C/D
    public string CorrectOption { get; set; } = "A";

    public string Difficulty { get; set; } = "Easy"; // Easy/Medium/Hard
    public int Marks { get; set; } = 1;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;
}
