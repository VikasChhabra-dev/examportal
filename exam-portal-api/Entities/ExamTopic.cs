using System.ComponentModel.DataAnnotations;

namespace ExamPortal.Api.Entities;

public class ExamTopic
{
    [Key]
    public int ExamTopicId { get; set; }

    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;

    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;
}
