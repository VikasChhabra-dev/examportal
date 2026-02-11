using ExamPortal.Api.Data;
using ExamPortal.Api.Entities;
using ExamPortal.Api.Security;

namespace ExamPortal.Api;

public static class DemoSeeder
{
    public static async Task SeedAsync(AppDbContext db, IServiceProvider sp)
    {
        if (db.Users.Any()) return;

        var hasher = sp.GetRequiredService<PasswordHasher>();

        // Classes
        var c1 = new SchoolClass { ClassName = "Class 10" };
        var c2 = new SchoolClass { ClassName = "Class 11" };
        db.Classes.AddRange(c1, c2);
        await db.SaveChangesAsync();

        // Subjects
        var s1 = new Subject { ClassId = c1.ClassId, SubjectName = "Math" };
        var s2 = new Subject { ClassId = c1.ClassId, SubjectName = "Science" };
        db.Subjects.AddRange(s1, s2);
        await db.SaveChangesAsync();

        // Topics
        db.Topics.AddRange(
            new Topic { SubjectId = s1.SubjectId, TopicName = "Algebra" },
            new Topic { SubjectId = s1.SubjectId, TopicName = "Geometry" },
            new Topic { SubjectId = s2.SubjectId, TopicName = "Physics" },
            new Topic { SubjectId = s2.SubjectId, TopicName = "Chemistry" }
        );
        await db.SaveChangesAsync();

        // Users
        db.Users.AddRange(
            new AppUser { FullName = "Admin", Email = "admin@demo.com", Role = "Admin", PasswordHash = hasher.Hash("Admin@123") },
            new AppUser { FullName = "Teacher Demo", Email = "teacher@demo.com", Role = "Teacher", PasswordHash = hasher.Hash("Teacher@123") },
            new AppUser { FullName = "Student Demo", Email = "student@demo.com", Role = "Student", ClassId = c1.ClassId, PasswordHash = hasher.Hash("Student@123") }
        );

        await db.SaveChangesAsync();
    }
}
