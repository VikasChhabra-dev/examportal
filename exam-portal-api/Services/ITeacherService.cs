using ExamPortal.Api.DTOs.Teacher;

namespace ExamPortal.Api.Services;

public interface ITeacherService
{
    Task<List<QuestionResponseDto>> GetQuestionsAsync(int teacherId);
    Task<QuestionResponseDto> CreateQuestionAsync(int teacherId, CreateQuestionRequestDto dto);
    Task DeleteQuestionAsync(int teacherId, int questionId);

    Task<List<ExamResponseDto>> GetExamsAsync(int teacherId);
    Task<ExamResponseDto> CreateExamAsync(int teacherId, CreateExamRequestDto dto);
    Task PublishExamAsync(int teacherId, int examId);

    Task<List<ExamQuestionResponseDto>> GetExamQuestionsAsync(int teacherId, int examId);
    Task AddQuestionToExamAsync(int teacherId, int examId, AddRemoveQuestionRequestDto dto);
    Task RemoveQuestionFromExamAsync(int teacherId, int examId, AddRemoveQuestionRequestDto dto);

    Task<List<TeacherExamResultResponseDto>> GetExamResultsAsync(int teacherId, int examId);

    Task<List<ExamTopicDto>> GetExamTopicsAsync(int examId, int teacherId);
}
