using ExamPortal.Api.DTOs.Student;
using ExamPortal.Api.Entities;
using ExamPortal.Api.Repositories;
using System.Text.Json;

namespace ExamPortal.Api.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    private readonly IUserRepository _users;

    public StudentService(IStudentRepository repo, IUserRepository users)
    {
        _repo = repo;
        _users = users;
    }

    public async Task<List<StudentPublishedExamResponseDto>> GetPublishedExamsAsync(int studentId)
    {
        var student = await _users.GetByIdAsync(studentId) ?? throw new Exception("Student not found");
        if (student.ClassId == null) return new();

        var exams = await _repo.GetPublishedExamsForClassAsync(student.ClassId.Value);

        return exams.Select(x => new StudentPublishedExamResponseDto
        {
            ExamId = x.ExamId,
            ClassId = x.ClassId,
            SubjectId = x.SubjectId,
            ExamTitle = x.ExamTitle,
            DurationMinutes = x.DurationMinutes,
            TotalMarks = x.TotalMarks
        }).ToList();
    }

    public async Task<StartExamResponseDto> StartExamAsync(int studentId, int examId)
    {
        var exam = await _repo.GetPublishedExamAsync(examId) ?? throw new Exception("Exam not found or not published");

        var existing = await _repo.GetLatestAttemptForStudentAsync(studentId, examId);

        if (existing != null)
        {
            if (existing.Status == "Submitted")
                throw new Exception("You already submitted this exam.");

            return new StartExamResponseDto
            {
                AttemptId = existing.AttemptId,
                IsResumed = true,
                Status = existing.Status
            };
        }

        var attempt = new StudentExamAttempt
        {
            ExamId = examId,
            StudentId = studentId,
            Status = "InProgress",
            StartTimeUtc = DateTime.UtcNow,
            RemainingSeconds = exam.DurationMinutes * 60,
            TotalMarks = exam.TotalMarks
        };

        await _repo.AddAttemptAsync(attempt);
        await _repo.SaveAsync();

        return new StartExamResponseDto
        {
            AttemptId = attempt.AttemptId,
            IsResumed = false,
            Status = attempt.Status
        };
    }

    public async Task<StudentExamDetailsResponseDto> GetExamDetailsAsync(int studentId, int examId)
    {
        var exam = await _repo.GetPublishedExamAsync(examId) ?? throw new Exception("Exam not found");
        return new StudentExamDetailsResponseDto
        {
            ExamId = exam.ExamId,
            ExamTitle = exam.ExamTitle,
            DurationMinutes = exam.DurationMinutes,
            TotalMarks = exam.TotalMarks
        };
    }

    public async Task<List<StudentQuestionResponseDto>> GetExamQuestionsAsync(int studentId, int examId)
    {
        var exam = await _repo.GetPublishedExamAsync(examId) ?? throw new Exception("Exam not found");

        // only questions included in exam
        var questions = exam.ExamQuestions.Select(x => x.Question).Where(q => q.IsActive).ToList();

        return questions.Select(q => new StudentQuestionResponseDto
        {
            QuestionId = q.QuestionId,
            TopicId = q.TopicId,
            QuestionText = q.QuestionText,
            OptionA = q.OptionA,
            OptionB = q.OptionB,
            OptionC = q.OptionC,
            OptionD = q.OptionD,
            Marks = q.Marks
        }).ToList();
    }

    public async Task<AttemptProgressResponseDto> GetAttemptProgressAsync(int studentId, int attemptId)
    {
        var attempt = await _repo.GetAttemptAsync(attemptId) ?? throw new Exception("Attempt not found");
        if (attempt.StudentId != studentId) throw new Exception("Not allowed");

        var progress = await _repo.GetAttemptProgressAsync(attemptId);

        if (progress == null)
        {
            return new AttemptProgressResponseDto
            {
                AttemptId = attemptId,
                RemainingSeconds = attempt.RemainingSeconds,
                Answers = new(),
                LastSavedOnUtc = DateTime.UtcNow
            };
        }

        var answers = JsonSerializer.Deserialize<List<AttemptAnswerDto>>(progress.AnswersJson ?? "[]") ?? new();

        return new AttemptProgressResponseDto
        {
            AttemptId = attemptId,
            RemainingSeconds = progress.RemainingSeconds,
            Answers = answers,
            LastSavedOnUtc = progress.LastSavedOnUtc
        };
    }

    public async Task SaveAttemptProgressAsync(int studentId, int attemptId, SaveAttemptProgressRequestDto dto)
    {
        var attempt = await _repo.GetAttemptAsync(attemptId) ?? throw new Exception("Attempt not found");
        if (attempt.StudentId != studentId) throw new Exception("Not allowed");

        if (attempt.Status == "Submitted")
            throw new Exception("Exam already submitted.");

        var progress = await _repo.GetAttemptProgressAsync(attemptId);
        if (progress == null)
        {
            progress = new StudentExamAttemptProgress { AttemptId = attemptId };
            await _repo.AddAttemptProgressAsync(progress);
        }

        progress.RemainingSeconds = dto.RemainingSeconds;
        progress.AnswersJson = JsonSerializer.Serialize(dto.Answers);
        progress.LastSavedOnUtc = DateTime.UtcNow;

        attempt.RemainingSeconds = dto.RemainingSeconds;

        await _repo.SaveAsync();
    }

    public async Task SubmitExamAsync(int studentId, SubmitExamRequestDto dto)
    {
        var attempt = await _repo.GetAttemptAsync(dto.AttemptId) ?? throw new Exception("Attempt not found");
        if (attempt.StudentId != studentId) throw new Exception("Not allowed");

        if (attempt.Status == "Submitted")
            throw new Exception("Exam already submitted.");

        var exam = await _repo.GetPublishedExamAsync(attempt.ExamId) ?? throw new Exception("Exam not found");
        var examQuestions = exam.ExamQuestions.Select(x => x.Question).Where(q => q.IsActive).ToList();

        // Build lookup for correctness
        var qMap = examQuestions.ToDictionary(x => x.QuestionId, x => x);

        int score = 0;
        int total = exam.TotalMarks;

        foreach (var a in dto.Answers)
        {
            if (!qMap.ContainsKey(a.QuestionId)) continue;

            var q = qMap[a.QuestionId];
            var isCorrect = string.Equals(q.CorrectOption, a.SelectedOption, StringComparison.OrdinalIgnoreCase);
            var marksAwarded = isCorrect ? q.Marks : 0;

            score += marksAwarded;

            await _repo.AddOrUpdateAnswerAsync(new StudentExamAnswer
            {
                AttemptId = attempt.AttemptId,
                QuestionId = q.QuestionId,
                SelectedOption = a.SelectedOption,
                IsCorrect = isCorrect,
                MarksAwarded = marksAwarded
            });
        }

        attempt.Score = score;
        attempt.TotalMarks = total;
        attempt.Status = "Submitted";
        attempt.EndTimeUtc = DateTime.UtcNow;
        attempt.RemainingSeconds = 0;

        await _repo.SaveAsync();
    }

    public async Task<List<StudentResultResponseDto>> GetMyResultsAsync(int studentId)
    {
        var list = await _repo.GetStudentResultsAsync(studentId);
        return list.Select(x => new StudentResultResponseDto
        {
            AttemptId = x.AttemptId,
            ExamTitle = x.Exam.ExamTitle,
            Score = x.Score,
            TotalMarks = x.TotalMarks,
            StartTimeUtc = x.StartTimeUtc,
            EndTimeUtc = x.EndTimeUtc
        }).ToList();
    }
}
