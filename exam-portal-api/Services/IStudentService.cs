using ExamPortal.Api.DTOs.Student;

namespace ExamPortal.Api.Services;

public interface IStudentService
{
    Task<List<StudentPublishedExamResponseDto>> GetPublishedExamsAsync(int studentId);
    Task<StartExamResponseDto> StartExamAsync(int studentId, int examId);

    Task<StudentExamDetailsResponseDto> GetExamDetailsAsync(int studentId, int examId);
    Task<List<StudentQuestionResponseDto>> GetExamQuestionsAsync(int studentId, int examId);

    Task<AttemptProgressResponseDto> GetAttemptProgressAsync(int studentId, int attemptId);
    Task SaveAttemptProgressAsync(int studentId, int attemptId, SaveAttemptProgressRequestDto dto);

    Task SubmitExamAsync(int studentId, SubmitExamRequestDto dto);

    Task<List<StudentResultResponseDto>> GetMyResultsAsync(int studentId);
}
