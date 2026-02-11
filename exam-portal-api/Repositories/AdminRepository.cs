using ExamPortal.Api.Data;
using ExamPortal.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Api.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly AppDbContext _db;

    public AdminRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<SchoolClass>> GetClassesAsync()
        => _db.Classes.Where(x => x.IsActive).OrderBy(x => x.ClassName).ToListAsync();

    public Task<SchoolClass?> GetClassAsync(int classId)
        => _db.Classes.FirstOrDefaultAsync(x => x.ClassId == classId);

    public async Task AddClassAsync(SchoolClass c)
        => await _db.Classes.AddAsync(c);

    public Task<List<Subject>> GetSubjectsAsync(int? classId)
    {
        var q = _db.Subjects.Where(x => x.IsActive);
        if (classId.HasValue) q = q.Where(x => x.ClassId == classId.Value);
        return q.OrderBy(x => x.SubjectName).ToListAsync();
    }

    public Task<Subject?> GetSubjectAsync(int subjectId)
        => _db.Subjects.FirstOrDefaultAsync(x => x.SubjectId == subjectId);

    public async Task AddSubjectAsync(Subject s)
        => await _db.Subjects.AddAsync(s);

    public Task<List<Topic>> GetTopicsAsync(int? subjectId)
    {
        var q = _db.Topics.Where(x => x.IsActive);
        if (subjectId.HasValue) q = q.Where(x => x.SubjectId == subjectId.Value);
        return q.OrderBy(x => x.TopicName).ToListAsync();
    }

    public Task<Topic?> GetTopicAsync(int topicId)
        => _db.Topics.FirstOrDefaultAsync(x => x.TopicId == topicId);

    public async Task AddTopicAsync(Topic t)
        => await _db.Topics.AddAsync(t);

    public Task<List<AppUser>> GetTeachersAsync()
        => _db.Users.Where(x => x.Role == "Teacher").OrderBy(x => x.FullName).ToListAsync();

    public Task<List<AppUser>> GetStudentsAsync()
        => _db.Users.Where(x => x.Role == "Student").OrderBy(x => x.FullName).ToListAsync();

    public Task<AppUser?> GetUserAsync(int userId)
        => _db.Users.FirstOrDefaultAsync(x => x.UserId == userId);

    public async Task AddUserAsync(AppUser u)
        => await _db.Users.AddAsync(u);

    public Task SaveAsync() => _db.SaveChangesAsync();
}
