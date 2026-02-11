namespace ExamPortal.Api.DTOs.Student;

public class StudentPublishedExamResponseDto
{
    public int ExamId { get; set; }
    public int ClassId { get; set; }
    public int SubjectId { get; set; }
    public string ExamTitle { get; set; } = "";
    public int DurationMinutes { get; set; }
    public int TotalMarks { get; set; }
}

public class StudentExamDetailsResponseDto
{
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = "";
    public int DurationMinutes { get; set; }
    public int TotalMarks { get; set; }
}

public class StudentQuestionResponseDto
{
    public int QuestionId { get; set; }
    public int TopicId { get; set; }
    public string QuestionText { get; set; } = "";

    public string OptionA { get; set; } = "";
    public string OptionB { get; set; } = "";
    public string OptionC { get; set; } = "";
    public string OptionD { get; set; } = "";

    public int Marks { get; set; }
}

public class StartExamResponseDto
{
    public int AttemptId { get; set; }
    public bool IsResumed { get; set; }
    public string Status { get; set; } = "";
}

public class SubmitExamRequestDto
{
    public int AttemptId { get; set; }
    public List<SubmitAnswerDto> Answers { get; set; } = new();
}

public class SubmitAnswerDto
{
    public int QuestionId { get; set; }
    public string SelectedOption { get; set; } = "";
}

public class StudentResultResponseDto
{
    public int AttemptId { get; set; }
    public string ExamTitle { get; set; } = "";
    public int Score { get; set; }
    public int TotalMarks { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime? EndTimeUtc { get; set; }
}

public class AttemptAnswerDto
{
    public int QuestionId { get; set; }
    public string SelectedOption { get; set; } = "";
}

public class SaveAttemptProgressRequestDto
{
    public int RemainingSeconds { get; set; }
    public List<AttemptAnswerDto> Answers { get; set; } = new();
}

public class AttemptProgressResponseDto
{
    public int AttemptId { get; set; }
    public int RemainingSeconds { get; set; }
    public List<AttemptAnswerDto> Answers { get; set; } = new();
    public DateTime LastSavedOnUtc { get; set; }
}
