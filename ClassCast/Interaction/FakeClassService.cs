using ClassCast.Shared.Models.Class;

namespace ClassCast;

// Pretends to be the server until B3's part is ready.
public class FakeClassService : IClassService
{
    public event Action<Student>? HandChanged;
    public event Action<int[]>? ResultsChanged;

    // Every second, one made-up student answers the open question.
    readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    int[] counts = Array.Empty<int>();

    public FakeClassService()
    {
        timer.Tick += (s, e) =>
        {
            if (counts.Sum() >= 24) { timer.Stop(); return; }
            counts[Random.Shared.Next(counts.Length)]++;
            ResultsChanged?.Invoke((int[])counts.Clone());
        };
    }

    public Task SendAnnouncement(Announcement announcement) => Task.CompletedTask;
    public Task ClearHand(string rollNumber) => Task.CompletedTask;

    public Task PublishQuestion(Question question)
    {
        counts = new int[question.Options.Count];
        timer.Start();
        return Task.CompletedTask;
    }

    public Task CloseQuestion()
    {
        timer.Stop();
        return Task.CompletedTask;
    }

    // For testing: a made-up student raises a hand.
    public void RaiseTestHand()
    {
        int n = Random.Shared.Next(1, 25);
        HandChanged?.Invoke(new Student
        {
            Name = "Test student " + n,
            RollNumber = n.ToString("000"),
            HandRaised = true
        });
    }
}