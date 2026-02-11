using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class Topic
{
    [Key]
    public int TopicId { get; set; }

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public string TopicName { get; set; } = "";
    public bool IsActive { get; set; } = true;
}
