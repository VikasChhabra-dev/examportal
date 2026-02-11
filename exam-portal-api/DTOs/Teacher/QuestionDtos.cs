namespace ExamPortal.Api.DTOs.Teacher;

public class QuestionResponseDto
{
    public int QuestionId { get; set; }
    public int ClassId { get; set; }
    public int SubjectId { get; set; }
    public int TopicId { get; set; }

    public string QuestionText { get; set; } = "";

    public string OptionA { get; set; } = "";
    public string OptionB { get; set; } = "";
    public string OptionC { get; set; } = "";
    public string OptionD { get; set; } = "";

    public string CorrectOption { get; set; } = "A";
    public string Difficulty { get; set; } = "Easy";
    public int Marks { get; set; }
}

public class CreateQuestionRequestDto
{
    public int ClassId { get; set; }
    public int SubjectId { get; set; }
    public int TopicId { get; set; }

    public string QuestionText { get; set; } = "";

    public string OptionA { get; set; } = "";
    public string OptionB { get; set; } = "";
    public string OptionC { get; set; } = "";
    public string OptionD { get; set; } = "";

    public string CorrectOption { get; set; } = "A";
    public string Difficulty { get; set; } = "Easy";
    public int Marks { get; set; } = 1;
}
