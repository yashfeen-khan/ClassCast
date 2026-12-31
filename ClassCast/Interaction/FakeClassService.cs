using ClassCast.Shared.Models.Class;

namespace ClassCast;

// Pretends to be the server until B3's part is ready.
public class FakeClassService : IClassService
{
    public Task SendAnnouncement(Announcement announcement) => Task.CompletedTask;
}
