using ClassCast.Shared.Models.Class;

namespace ClassCast;

// Pretends to be the server until B3's part is ready.
public class FakeClassService : IClassService
{
    public event Action<Student>? HandChanged;

    public Task SendAnnouncement(Announcement announcement) => Task.CompletedTask;
    public Task ClearHand(string rollNumber) => Task.CompletedTask;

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