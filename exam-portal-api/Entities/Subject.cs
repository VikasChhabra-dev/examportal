using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class Subject
{
    [Key]
    public int SubjectId { get; set; }

    public int ClassId { get; set; }
    public SchoolClass Class { get; set; } = null!;

    public string SubjectName { get; set; } = "";
    public bool IsActive { get; set; } = true;

    public ICollection<Topic> Topics { get; set; } = new List<Topic>();
}
