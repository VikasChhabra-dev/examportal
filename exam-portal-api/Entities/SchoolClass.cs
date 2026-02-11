using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class SchoolClass
{
    [Key]
    public int ClassId { get; set; }
    public string ClassName { get; set; } = "";

    public bool IsActive { get; set; } = true;

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
