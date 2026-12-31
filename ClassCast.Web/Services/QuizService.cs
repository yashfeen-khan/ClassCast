using ClassCast.Shared;

namespace ClassCast.Web.Services;

public class QuizService
{
    public Question? Current { get; private set; }
    public int? SelectedIndex { get; private set; }
    public bool HasSubmitted { get; private set; }

    public bool IsCorrect =>
        HasSubmitted && SelectedIndex == Current?.CorrectIndex;

    public event Action? OnChange;

    // Called when a new question arrives
    public void ShowQuestion(Question question)
    {
        Current = question;
        SelectedIndex = null;
        HasSubmitted = false;
        OnChange?.Invoke();
    }

    public void SelectOption(int index)
    {
        if (Current is null || !Current.IsOpen || HasSubmitted) return;
        SelectedIndex = index;
        OnChange?.Invoke();
    }

    public void Submit()
    {
        if (Current is null || !Current.IsOpen || SelectedIndex is null) return;
        HasSubmitted = true;
        OnChange?.Invoke();
    }

    public void CloseQuestion()
    {
        if (Current is null) return;
        Current.IsOpen = false;
        OnChange?.Invoke();
    }
}