using ExamPortal.Api.Data;
using ExamPortal.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Api.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;

    public StudentRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Exam>> GetPublishedExamsForClassAsync(int classId)
        => _db.Exams.Where(x => x.Status == "Published" && x.ClassId == classId)
            .OrderByDescending(x => x.ExamId)
            .ToListAsync();

    public Task<Exam?> GetPublishedExamAsync(int examId)
        => _db.Exams.Include(x => x.ExamQuestions).ThenInclude(eq => eq.Question)
            .FirstOrDefaultAsync(x => x.ExamId == examId && x.Status == "Published");

    public Task<StudentExamAttempt?> GetAttemptAsync(int attemptId)
        => _db.StudentExamAttempts.Include(x => x.Exam).FirstOrDefaultAsync(x => x.AttemptId == attemptId);

    public Task<StudentExamAttempt?> GetLatestAttemptForStudentAsync(int studentId, int examId)
        => _db.StudentExamAttempts
            .Where(x => x.StudentId == studentId && x.ExamId == examId)
            .OrderByDescending(x => x.AttemptId)
            .FirstOrDefaultAsync();

    public async Task AddAttemptAsync(StudentExamAttempt attempt)
        => await _db.StudentExamAttempts.AddAsync(attempt);

    public Task<List<StudentExamAnswer>> GetAttemptAnswersAsync(int attemptId)
        => _db.StudentExamAnswers.Where(x => x.AttemptId == attemptId).ToListAsync();

    public async Task AddOrUpdateAnswerAsync(StudentExamAnswer answer)
    {
        var existing = await _db.StudentExamAnswers.FirstOrDefaultAsync(x => x.AttemptId == answer.AttemptId && x.QuestionId == answer.QuestionId);
        if (existing == null)
        {
            await _db.StudentExamAnswers.AddAsync(answer);
        }
        else
        {
            existing.SelectedOption = answer.SelectedOption;
            existing.IsCorrect = answer.IsCorrect;
            existing.MarksAwarded = answer.MarksAwarded;
        }
    }

    public Task<StudentExamAttemptProgress?> GetAttemptProgressAsync(int attemptId)
        => _db.StudentExamAttemptProgresses.FirstOrDefaultAsync(x => x.AttemptId == attemptId);

    public async Task AddAttemptProgressAsync(StudentExamAttemptProgress progress)
        => await _db.StudentExamAttemptProgresses.AddAsync(progress);

    public Task<List<StudentExamAttempt>> GetStudentResultsAsync(int studentId)
        => _db.StudentExamAttempts.Include(x => x.Exam)
            .Where(x => x.StudentId == studentId && x.Status == "Submitted")
            .OrderByDescending(x => x.AttemptId)
            .ToListAsync();

    public Task SaveAsync() => _db.SaveChangesAsync();
}
