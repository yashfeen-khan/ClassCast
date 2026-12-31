using System.Security.Cryptography;
using ClassCast.Shared;

namespace ClassCast.Web.Services;

public class SessionService
{
    private readonly object _lock = new();
    private readonly Dictionary<string, int> _openPages = new(StringComparer.OrdinalIgnoreCase);
    private ClassSession? _session;

    // Pages listen to this to refresh themselves
    public event Action? Changed;

    public string CreateSession()
    {
        string code;
        lock (_lock)
        {
            if (_session == null)
            {
                string text = RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZ23456789", 6);
                _session = new ClassSession { Code = $"{text[..3]}-{text[3..]}" };
            }
            code = _session.Code;
        }
        Changed?.Invoke();
        return code;
    }

    public void EndSession()
    {
        lock (_lock)
        {
            _session = null;
            _openPages.Clear();
        }
        Changed?.Invoke();
    }

    // Returns null on success, otherwise the error to show
    public string? Join(string code, string name, string rollNumber)
    {
        code = code.Trim();
        name = name.Trim();
        rollNumber = rollNumber.Trim();

        if (name == "" || rollNumber == "")
            return "Enter your name and roll number.";

        lock (_lock)
        {
            if (_session == null || !_session.Code.Equals(code, StringComparison.OrdinalIgnoreCase))
                return "Wrong or ended session code.";

            var existing = Find(rollNumber);
            if (existing != null)
            {
                // Same student coming back: don't add them twice
                return existing.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                    ? null
                    : "This roll number is already in use.";
            }

            if (_session.Students.Count >= ClassSession.MaxStudents)
                return "Class full.";

            _session.Students.Add(new Student { Name = name, RollNumber = rollNumber, IsConnected = false });
        }
        Changed?.Invoke();
        return null;
    }

    // Called when a student's classroom page opens
    public void Connect(string rollNumber) => UpdatePages(rollNumber, +1);

    // Called when it closes or loses connection
    public void Disconnect(string rollNumber) => UpdatePages(rollNumber, -1);

    public List<Student> GetStudents()
    {
        lock (_lock)
        {
            return _session?.Students.ToList() ?? new List<Student>();
        }
    }

    private Student? Find(string rollNumber) =>
        _session?.Students.FirstOrDefault(s => s.RollNumber.Equals(rollNumber, StringComparison.OrdinalIgnoreCase));

    private void UpdatePages(string rollNumber, int change)
    {
        lock (_lock)
        {
            var student = Find(rollNumber);
            if (student == null) return;

            int count = Math.Max(0, _openPages.GetValueOrDefault(student.RollNumber) + change);
            _openPages[student.RollNumber] = count;
            student.IsConnected = count > 0;
        }
        Changed?.Invoke();
    }
}