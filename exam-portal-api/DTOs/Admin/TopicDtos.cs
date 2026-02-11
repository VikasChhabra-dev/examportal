namespace ExamPortal.Api.DTOs.Admin;

public class TopicResponseDto
{
    public int TopicId { get; set; }
    public int SubjectId { get; set; }
    public string TopicName { get; set; } = "";
}

public class CreateTopicRequestDto
{
    public int SubjectId { get; set; }
    public string TopicName { get; set; } = "";
}
