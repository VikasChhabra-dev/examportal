using ExamPortal.Api.Data;
using ExamPortal.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Api.Repositories;

public class TeacherRepository : ITeacherRepository
{
    private readonly AppDbContext _db;

    public TeacherRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Question>> GetTeacherQuestionsAsync(int teacherId)
        => _db.Questions.Where(x => x.TeacherId == teacherId && x.IsActive)
            .OrderByDescending(x => x.QuestionId)
            .ToListAsync();

    public Task<Question?> GetTeacherQuestionAsync(int teacherId, int questionId)
        => _db.Questions.FirstOrDefaultAsync(x => x.TeacherId == teacherId && x.QuestionId == questionId);

    public async Task AddQuestionAsync(Question q)
        => await _db.Questions.AddAsync(q);

    public Task<List<Exam>> GetTeacherExamsAsync(int teacherId)
        => _db.Exams
            .Include(x => x.ExamTopics).ThenInclude(x => x.Topic)
            .Where(x => x.TeacherId == teacherId)
            .OrderByDescending(x => x.ExamId)
            .ToListAsync();

    public Task<Exam?> GetTeacherExamAsync(int teacherId, int examId)
        => _db.Exams
            .Include(x => x.ExamTopics).ThenInclude(x => x.Topic)
            .Include(x => x.ExamQuestions)
            .FirstOrDefaultAsync(x => x.TeacherId == teacherId && x.ExamId == examId);

    public async Task AddExamAsync(Exam e)
        => await _db.Exams.AddAsync(e);

    public Task<List<Question>> GetQuestionsForExamBuilderAsync(int teacherId, int classId, int subjectId, List<int> topicIds)
    {
        var q = _db.Questions.Where(x => x.TeacherId == teacherId && x.IsActive && x.ClassId == classId && x.SubjectId == subjectId);
        if (topicIds.Any()) q = q.Where(x => topicIds.Contains(x.TopicId));
        return q.OrderByDescending(x => x.QuestionId).ToListAsync();
    }

    public Task<List<ExamQuestion>> GetExamQuestionsAsync(int examId)
        => _db.ExamQuestions.Include(x => x.Question).Where(x => x.ExamId == examId).ToListAsync();

    public Task<List<StudentExamAttempt>> GetExamAttemptsAsync(int teacherId, int examId)
        => _db.StudentExamAttempts
            .Include(x => x.Student)
            .Include(x => x.Exam)
            .Where(x => x.ExamId == examId && x.Exam.TeacherId == teacherId && x.Status == "Submitted")
            .OrderByDescending(x => x.AttemptId)
            .ToListAsync();

    public Task SaveAsync() => _db.SaveChangesAsync();
}
