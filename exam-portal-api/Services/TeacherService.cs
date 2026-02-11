using ExamPortal.Api.DTOs.Teacher;
using ExamPortal.Api.Entities;
using ExamPortal.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExamPortal.Api.Services;

public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _repo;

    public TeacherService(ITeacherRepository repo)
    {
        _repo = repo;
    }


    public async Task<List<QuestionResponseDto>> GetQuestionsAsync(int teacherId)
    {
        var list = await _repo.GetTeacherQuestionsAsync(teacherId);
        return list.Select(ToQuestionDto).ToList();
    }

    public async Task<QuestionResponseDto> CreateQuestionAsync(int teacherId, CreateQuestionRequestDto dto)
    {
        var q = new Question
        {
            TeacherId = teacherId,
            ClassId = dto.ClassId,
            SubjectId = dto.SubjectId,
            TopicId = dto.TopicId,
            QuestionText = dto.QuestionText.Trim(),
            OptionA = dto.OptionA.Trim(),
            OptionB = dto.OptionB.Trim(),
            OptionC = dto.OptionC.Trim(),
            OptionD = dto.OptionD.Trim(),
            CorrectOption = dto.CorrectOption,
            Difficulty = dto.Difficulty,
            Marks = dto.Marks
        };

        await _repo.AddQuestionAsync(q);
        await _repo.SaveAsync();

        return ToQuestionDto(q);
    }

    public async Task DeleteQuestionAsync(int teacherId, int questionId)
    {
        var q = await _repo.GetTeacherQuestionAsync(teacherId, questionId) ?? throw new Exception("Question not found");
        q.IsActive = false;
        await _repo.SaveAsync();
    }

    public async Task<List<ExamResponseDto>> GetExamsAsync(int teacherId)
    {
        var list = await _repo.GetTeacherExamsAsync(teacherId);
        return list.Select(x => new ExamResponseDto
        {
            ExamId = x.ExamId,
            ClassId = x.ClassId,
            SubjectId = x.SubjectId,
            ExamTitle = x.ExamTitle,
            DurationMinutes = x.DurationMinutes,
            TotalMarks = x.TotalMarks,
            Status = x.Status,
            TopicIds = x.ExamTopics.Select(et => et.TopicId).ToList()
        }).ToList();
    }

    public async Task<ExamResponseDto> CreateExamAsync(int teacherId, CreateExamRequestDto dto)
    {
        var exam = new Exam
        {
            TeacherId = teacherId,
            ClassId = dto.ClassId,
            SubjectId = dto.SubjectId,
            ExamTitle = dto.ExamTitle.Trim(),
            DurationMinutes = dto.DurationMinutes,
            TotalMarks = dto.TotalMarks,
            Status = "Draft"
        };

        foreach (var tid in dto.TopicIds.Distinct())
        {
            exam.ExamTopics.Add(new ExamTopic { TopicId = tid });
        }

        await _repo.AddExamAsync(exam);
        await _repo.SaveAsync();

        return new ExamResponseDto
        {
            ExamId = exam.ExamId,
            ClassId = exam.ClassId,
            SubjectId = exam.SubjectId,
            ExamTitle = exam.ExamTitle,
            DurationMinutes = exam.DurationMinutes,
            TotalMarks = exam.TotalMarks,
            Status = exam.Status,
            TopicIds = exam.ExamTopics.Select(x => x.TopicId).ToList()
        };
    }

    public async Task PublishExamAsync(int teacherId, int examId)
    {
        var exam = await _repo.GetTeacherExamAsync(teacherId, examId) ?? throw new Exception("Exam not found");
        exam.Status = "Published";
        await _repo.SaveAsync();
    }

    public async Task<List<ExamQuestionResponseDto>> GetExamQuestionsAsync(int teacherId, int examId)
    {
        var exam = await _repo.GetTeacherExamAsync(teacherId, examId) ?? throw new Exception("Exam not found");

        var list = await _repo.GetExamQuestionsAsync(examId);
        return list.Select(x => new ExamQuestionResponseDto
        {
            QuestionId = x.QuestionId,
            TopicId = x.Question.TopicId,
            QuestionText = x.Question.QuestionText,
            Difficulty = x.Question.Difficulty,
            Marks = x.Question.Marks
        }).ToList();
    }

    public async Task AddQuestionToExamAsync(int teacherId, int examId, AddRemoveQuestionRequestDto dto)
    {
        var exam = await _repo.GetTeacherExamAsync(teacherId, examId) ?? throw new Exception("Exam not found");
        if (exam.Status != "Draft") throw new Exception("Cannot modify published exam");

        if (exam.ExamQuestions.Any(x => x.QuestionId == dto.QuestionId)) return;

        exam.ExamQuestions.Add(new ExamQuestion { QuestionId = dto.QuestionId });
        await _repo.SaveAsync();
    }

    public async Task RemoveQuestionFromExamAsync(int teacherId, int examId, AddRemoveQuestionRequestDto dto)
    {
        var exam = await _repo.GetTeacherExamAsync(teacherId, examId) ?? throw new Exception("Exam not found");
        if (exam.Status != "Draft") throw new Exception("Cannot modify published exam");

        var link = exam.ExamQuestions.FirstOrDefault(x => x.QuestionId == dto.QuestionId);
        if (link == null) return;

        exam.ExamQuestions.Remove(link);
        await _repo.SaveAsync();
    }

    public async Task<List<TeacherExamResultResponseDto>> GetExamResultsAsync(int teacherId, int examId)
    {
        var list = await _repo.GetExamAttemptsAsync(teacherId, examId);
        return list.Select(x => new TeacherExamResultResponseDto
        {
            AttemptId = x.AttemptId,
            StudentName = x.Student.FullName,
            StudentEmail = x.Student.Email,
            Score = x.Score,
            TotalMarks = x.TotalMarks,
            StartTimeUtc = x.StartTimeUtc,
            EndTimeUtc = x.EndTimeUtc
        }).ToList();
    }

    private static QuestionResponseDto ToQuestionDto(Question q) => new()
    {
        QuestionId = q.QuestionId,
        ClassId = q.ClassId,
        SubjectId = q.SubjectId,
        TopicId = q.TopicId,
        QuestionText = q.QuestionText,
        OptionA = q.OptionA,
        OptionB = q.OptionB,
        OptionC = q.OptionC,
        OptionD = q.OptionD,
        CorrectOption = q.CorrectOption,
        Difficulty = q.Difficulty,
        Marks = q.Marks
    };

    public async Task<List<ExamTopicDto>> GetExamTopicsAsync(int examId, int teacherId)
    {
        var exam = await _repo.GetTeacherExamAsync(examId, teacherId);
        if (exam == null) throw new Exception("Exam not found");

        var list = exam.ExamTopics
            .Select(x => new ExamTopicDto
            {
                TopicId = x.TopicId,
                TopicName = x.Topic.TopicName
            })
            .OrderBy(x => x.TopicName)
            .ToList();

        return list;
    }



}