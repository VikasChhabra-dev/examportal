namespace ExamPortal.Api.DTOs.Admin;

public class ClassResponseDto
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = "";
}

public class CreateClassRequestDto
{
    public string ClassName { get; set; } = "";
}
