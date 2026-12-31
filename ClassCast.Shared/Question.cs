namespace ClassCast.Shared;

public class Question
{
    public string Text { get; set; } = "";
    public List<string> Options { get; set; } = new();
    public int CorrectIndex { get; set; }
    public bool IsOpen { get; set; }
}