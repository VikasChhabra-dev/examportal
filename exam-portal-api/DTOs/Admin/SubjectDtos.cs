namespace ExamPortal.Api.DTOs.Admin;

public class SubjectResponseDto
{
    public int SubjectId { get; set; }
    public int ClassId { get; set; }
    public string SubjectName { get; set; } = "";
}

public class CreateSubjectRequestDto
{
    public int ClassId { get; set; }
    public string SubjectName { get; set; } = "";
}
