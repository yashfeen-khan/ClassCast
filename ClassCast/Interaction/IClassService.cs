using ClassCast.Shared.Models.Class;

namespace ClassCast;

// What your screens need from the server. We add more lines later.
public interface IClassService
{
    Task SendAnnouncement(Announcement announcement);
}
