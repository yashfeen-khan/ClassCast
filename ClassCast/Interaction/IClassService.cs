using ClassCast.Shared.Models.Class;

namespace ClassCast;

// What your screens need from the server.
public interface IClassService
{
    Task SendAnnouncement(Announcement announcement);
    Task ClearHand(string rollNumber);
    Task PublishQuestion(Question question);
    Task CloseQuestion();

    event Action<Student>? HandChanged;
    event Action<int[]>? ResultsChanged; // number of answers for each option
}