using ClassCast.Shared.Models.Class;

namespace ClassCast.Web.Services;

public class AnnouncementService
{
    private readonly List<Announcement> _items = new();
    private readonly object _lock = new();
    public event Action? Changed;

    public void Add(Announcement announcement)
    {
        announcement.SentAt = DateTime.Now;
        lock (_lock) _items.Insert(0, announcement);
        Changed?.Invoke();
    }

    public List<Announcement> GetAll()
    {
        lock (_lock) return new List<Announcement>(_items); 
    }
}