using ExamPortal.Api.Entities;

namespace ExamPortal.Api.Repositories;

public interface IAdminRepository
{
    // Classes
    Task<List<SchoolClass>> GetClassesAsync();
    Task<SchoolClass?> GetClassAsync(int classId);
    Task AddClassAsync(SchoolClass c);
    Task SaveAsync();

    // Subjects
    Task<List<Subject>> GetSubjectsAsync(int? classId);
    Task<Subject?> GetSubjectAsync(int subjectId);
    Task AddSubjectAsync(Subject s);

    // Topics
    Task<List<Topic>> GetTopicsAsync(int? subjectId);
    Task<Topic?> GetTopicAsync(int topicId);
    Task AddTopicAsync(Topic t);

    // Users
    Task<List<AppUser>> GetTeachersAsync();
    Task<List<AppUser>> GetStudentsAsync();
    Task<AppUser?> GetUserAsync(int userId);
    Task AddUserAsync(AppUser u);
}
