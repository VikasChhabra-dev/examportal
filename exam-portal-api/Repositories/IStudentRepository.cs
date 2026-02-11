using ExamPortal.Api.Entities;

namespace ExamPortal.Api.Repositories;

public interface IStudentRepository
{
    Task<List<Exam>> GetPublishedExamsForClassAsync(int classId);
    Task<Exam?> GetPublishedExamAsync(int examId);

    Task<StudentExamAttempt?> GetAttemptAsync(int attemptId);
    Task<StudentExamAttempt?> GetLatestAttemptForStudentAsync(int studentId, int examId);

    Task AddAttemptAsync(StudentExamAttempt attempt);

    Task<List<StudentExamAnswer>> GetAttemptAnswersAsync(int attemptId);
    Task AddOrUpdateAnswerAsync(StudentExamAnswer answer);

    Task<StudentExamAttemptProgress?> GetAttemptProgressAsync(int attemptId);
    Task AddAttemptProgressAsync(StudentExamAttemptProgress progress);

    Task<List<StudentExamAttempt>> GetStudentResultsAsync(int studentId);

    Task SaveAsync();
}
