namespace ExamPortal.Api.DTOs.Teacher;

public class ExamResponseDto
{
    public int ExamId { get; set; }
    public int ClassId { get; set; }
    public int SubjectId { get; set; }
    public string ExamTitle { get; set; } = "";
    public int DurationMinutes { get; set; }
    public int TotalMarks { get; set; }
    public string Status { get; set; } = "Draft";
    public List<int> TopicIds { get; set; } = new();
}

public class CreateExamRequestDto
{
    public int ClassId { get; set; }
    public int SubjectId { get; set; }
    public string ExamTitle { get; set; } = "";
    public int DurationMinutes { get; set; } = 30;
    public int TotalMarks { get; set; } = 50;
    public List<int> TopicIds { get; set; } = new();
}

public class ExamQuestionResponseDto
{
    public int QuestionId { get; set; }
    public int TopicId { get; set; }
    public string QuestionText { get; set; } = "";
    public string Difficulty { get; set; } = "Easy";
    public int Marks { get; set; }
}

public class AddRemoveQuestionRequestDto
{
    public int QuestionId { get; set; }
}

public class TeacherExamResultResponseDto
{
    public int AttemptId { get; set; }
    public string StudentName { get; set; } = "";
    public string StudentEmail { get; set; } = "";
    public int Score { get; set; }
    public int TotalMarks { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime? EndTimeUtc { get; set; }
}
