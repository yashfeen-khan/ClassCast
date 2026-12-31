namespace ClassCast.Shared;

public class ClassSession
{
    public const int MaxStudents = 100;

    public string Code { get; set; } = "";
    public List<Student> Students { get; set; } = new();
}