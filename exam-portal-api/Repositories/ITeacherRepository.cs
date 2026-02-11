using ExamPortal.Api.Entities;

namespace ExamPortal.Api.Repositories;

public interface ITeacherRepository
{
    Task<List<Question>> GetTeacherQuestionsAsync(int teacherId);
    Task<Question?> GetTeacherQuestionAsync(int teacherId, int questionId);
    Task AddQuestionAsync(Question q);

    Task<List<Exam>> GetTeacherExamsAsync(int teacherId);
    Task<Exam?> GetTeacherExamAsync(int teacherId, int examId);
    Task AddExamAsync(Exam e);

    Task<List<Question>> GetQuestionsForExamBuilderAsync(int teacherId, int classId, int subjectId, List<int> topicIds);
    Task<List<ExamQuestion>> GetExamQuestionsAsync(int examId);

    Task SaveAsync();

    Task<List<StudentExamAttempt>> GetExamAttemptsAsync(int teacherId, int examId);
}
