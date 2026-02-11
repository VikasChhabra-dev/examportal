using ExamPortal.Api.DTOs.Admin;
using ExamPortal.Api.Entities;
using ExamPortal.Api.Repositories;
using ExamPortal.Api.Security;

namespace ExamPortal.Api.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _repo;
    private readonly PasswordHasher _hasher;

    public AdminService(IAdminRepository repo, PasswordHasher hasher)
    {
        _repo = repo;
        _hasher = hasher;
    }

    public async Task<List<ClassResponseDto>> GetClassesAsync()
    {
        var list = await _repo.GetClassesAsync();
        return list.Select(x => new ClassResponseDto { ClassId = x.ClassId, ClassName = x.ClassName }).ToList();
    }

    public async Task<ClassResponseDto> CreateClassAsync(CreateClassRequestDto dto)
    {
        var c = new SchoolClass { ClassName = dto.ClassName.Trim() };
        await _repo.AddClassAsync(c);
        await _repo.SaveAsync();
        return new ClassResponseDto { ClassId = c.ClassId, ClassName = c.ClassName };
    }

    public async Task<ClassResponseDto> UpdateClassAsync(int classId, CreateClassRequestDto dto)
    {
        var c = await _repo.GetClassAsync(classId) ?? throw new Exception("Class not found");
        c.ClassName = dto.ClassName.Trim();
        await _repo.SaveAsync();
        return new ClassResponseDto { ClassId = c.ClassId, ClassName = c.ClassName };
    }

    public async Task DeleteClassAsync(int classId)
    {
        var c = await _repo.GetClassAsync(classId) ?? throw new Exception("Class not found");
        c.IsActive = false;
        await _repo.SaveAsync();
    }

    public async Task<List<SubjectResponseDto>> GetSubjectsAsync(int? classId)
    {
        var list = await _repo.GetSubjectsAsync(classId);
        return list.Select(x => new SubjectResponseDto { SubjectId = x.SubjectId, ClassId = x.ClassId, SubjectName = x.SubjectName }).ToList();
    }

    public async Task<SubjectResponseDto> CreateSubjectAsync(CreateSubjectRequestDto dto)
    {
        var s = new Subject { ClassId = dto.ClassId, SubjectName = dto.SubjectName.Trim() };
        await _repo.AddSubjectAsync(s);
        await _repo.SaveAsync();
        return new SubjectResponseDto { SubjectId = s.SubjectId, ClassId = s.ClassId, SubjectName = s.SubjectName };
    }

    public async Task<SubjectResponseDto> UpdateSubjectAsync(int subjectId, CreateSubjectRequestDto dto)
    {
        var s = await _repo.GetSubjectAsync(subjectId) ?? throw new Exception("Subject not found");
        s.ClassId = dto.ClassId;
        s.SubjectName = dto.SubjectName.Trim();
        await _repo.SaveAsync();
        return new SubjectResponseDto { SubjectId = s.SubjectId, ClassId = s.ClassId, SubjectName = s.SubjectName };
    }

    public async Task DeleteSubjectAsync(int subjectId)
    {
        var s = await _repo.GetSubjectAsync(subjectId) ?? throw new Exception("Subject not found");
        s.IsActive = false;
        await _repo.SaveAsync();
    }

    public async Task<List<TopicResponseDto>> GetTopicsAsync(int? subjectId)
    {
        var list = await _repo.GetTopicsAsync(subjectId);
        return list.Select(x => new TopicResponseDto { TopicId = x.TopicId, SubjectId = x.SubjectId, TopicName = x.TopicName }).ToList();
    }

    public async Task<TopicResponseDto> CreateTopicAsync(CreateTopicRequestDto dto)
    {
        var t = new Topic { SubjectId = dto.SubjectId, TopicName = dto.TopicName.Trim() };
        await _repo.AddTopicAsync(t);
        await _repo.SaveAsync();
        return new TopicResponseDto { TopicId = t.TopicId, SubjectId = t.SubjectId, TopicName = t.TopicName };
    }

    public async Task<TopicResponseDto> UpdateTopicAsync(int topicId, CreateTopicRequestDto dto)
    {
        var t = await _repo.GetTopicAsync(topicId) ?? throw new Exception("Topic not found");
        t.SubjectId = dto.SubjectId;
        t.TopicName = dto.TopicName.Trim();
        await _repo.SaveAsync();
        return new TopicResponseDto { TopicId = t.TopicId, SubjectId = t.SubjectId, TopicName = t.TopicName };
    }

    public async Task DeleteTopicAsync(int topicId)
    {
        var t = await _repo.GetTopicAsync(topicId) ?? throw new Exception("Topic not found");
        t.IsActive = false;
        await _repo.SaveAsync();
    }

    public async Task<List<UserResponseDto>> GetTeachersAsync()
    {
        var list = await _repo.GetTeachersAsync();
        return list.Select(ToUserDto).ToList();
    }

    public async Task<UserResponseDto> CreateTeacherAsync(CreateTeacherRequestDto dto)
    {
        var u = new AppUser
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLower(),
            Role = "Teacher",
            PasswordHash = _hasher.Hash(dto.Password)
        };

        await _repo.AddUserAsync(u);
        await _repo.SaveAsync();
        return ToUserDto(u);
    }

    public async Task<List<UserResponseDto>> GetStudentsAsync()
    {
        var list = await _repo.GetStudentsAsync();
        return list.Select(ToUserDto).ToList();
    }

    public async Task<UserResponseDto> CreateStudentAsync(CreateStudentRequestDto dto)
    {
        var u = new AppUser
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLower(),
            Role = "Student",
            ClassId = dto.ClassId,
            PasswordHash = _hasher.Hash(dto.Password)
        };

        await _repo.AddUserAsync(u);
        await _repo.SaveAsync();
        return ToUserDto(u);
    }

    public async Task ResetPasswordAsync(int userId, ResetPasswordRequestDto dto)
    {
        var u = await _repo.GetUserAsync(userId) ?? throw new Exception("User not found");
        u.PasswordHash = _hasher.Hash(dto.NewPassword);
        await _repo.SaveAsync();
    }

    public async Task DisableUserAsync(int userId)
    {
        var u = await _repo.GetUserAsync(userId) ?? throw new Exception("User not found");
        u.IsActive = false;
        await _repo.SaveAsync();
    }

    private static UserResponseDto ToUserDto(AppUser u) => new()
    {
        UserId = u.UserId,
        FullName = u.FullName,
        Email = u.Email,
        Role = u.Role,
        IsActive = u.IsActive,
        ClassId = u.ClassId
    };
}
