using ExamPortal.Api.DTOs.Admin;

namespace ExamPortal.Api.Services;

public interface IAdminService
{
    Task<List<ClassResponseDto>> GetClassesAsync();
    Task<ClassResponseDto> CreateClassAsync(CreateClassRequestDto dto);
    Task<ClassResponseDto> UpdateClassAsync(int classId, CreateClassRequestDto dto);
    Task DeleteClassAsync(int classId);

    Task<List<SubjectResponseDto>> GetSubjectsAsync(int? classId);
    Task<SubjectResponseDto> CreateSubjectAsync(CreateSubjectRequestDto dto);
    Task<SubjectResponseDto> UpdateSubjectAsync(int subjectId, CreateSubjectRequestDto dto);
    Task DeleteSubjectAsync(int subjectId);

    Task<List<TopicResponseDto>> GetTopicsAsync(int? subjectId);
    Task<TopicResponseDto> CreateTopicAsync(CreateTopicRequestDto dto);
    Task<TopicResponseDto> UpdateTopicAsync(int topicId, CreateTopicRequestDto dto);
    Task DeleteTopicAsync(int topicId);

    Task<List<UserResponseDto>> GetTeachersAsync();
    Task<UserResponseDto> CreateTeacherAsync(CreateTeacherRequestDto dto);
    Task<List<UserResponseDto>> GetStudentsAsync();
    Task<UserResponseDto> CreateStudentAsync(CreateStudentRequestDto dto);

    Task ResetPasswordAsync(int userId, ResetPasswordRequestDto dto);
    Task DisableUserAsync(int userId);
}
