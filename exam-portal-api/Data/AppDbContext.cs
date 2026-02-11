using ExamPortal.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<SchoolClass> Classes => Set<SchoolClass>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Topic> Topics => Set<Topic>();

    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamTopic> ExamTopics => Set<ExamTopic>();
    public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();

    public DbSet<StudentExamAttempt> StudentExamAttempts => Set<StudentExamAttempt>();
    public DbSet<StudentExamAnswer> StudentExamAnswers => Set<StudentExamAnswer>();
    public DbSet<StudentExamAttemptProgress> StudentExamAttemptProgresses => Set<StudentExamAttemptProgress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // SQL Server: Prevent "multiple cascade paths"
        foreach (var fk in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }

        modelBuilder.Entity<AppUser>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<SchoolClass>()
            .HasMany(x => x.Subjects)
            .WithOne(x => x.Class)
            .HasForeignKey(x => x.ClassId);

        modelBuilder.Entity<Subject>()
            .HasMany(x => x.Topics)
            .WithOne(x => x.Subject)
            .HasForeignKey(x => x.SubjectId);

        modelBuilder.Entity<ExamTopic>()
            .HasIndex(x => new { x.ExamId, x.TopicId })
            .IsUnique();

        modelBuilder.Entity<ExamQuestion>()
            .HasIndex(x => new { x.ExamId, x.QuestionId })
            .IsUnique();

        modelBuilder.Entity<StudentExamAnswer>()
            .HasIndex(x => new { x.AttemptId, x.QuestionId })
            .IsUnique();

        modelBuilder.Entity<StudentExamAttemptProgress>()
            .HasIndex(x => x.AttemptId)
            .IsUnique();
    }
}
