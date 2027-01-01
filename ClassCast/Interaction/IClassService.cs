using ClassCast.Shared.Models.Class;

namespace ClassCast;

// What your screens need from the server.
public interface IClassService
{
    Task SendAnnouncement(Announcement announcement);
    Task ClearHand(string rollNumber);

    // Fires when a student raises or lowers a hand.
    event Action<Student>? HandChanged;
}