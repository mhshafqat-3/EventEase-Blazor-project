using EventEase.Models;
namespace EventEase.Services;
// Session-scoped demo data. Replace with a database for a production application.
public sealed class EventStore
{
    public List<EventInfo> Events { get; } = new()
    {
        new() { Id = 1, Title = "Blazor Basics Workshop", Description = "Learn component design, data binding and routing.", Date = DateTime.Today.AddDays(10), Location = "Online", Capacity = 25 },
        new() { Id = 2, Title = "Creative Coding Meetup", Description = "Meet learners and explore small C# projects.", Date = DateTime.Today.AddDays(17), Location = "Community Hall", Capacity = 30 },
        new() { Id = 3, Title = "Web Accessibility Lab", Description = "Practice inclusive, keyboard-friendly interfaces.", Date = DateTime.Today.AddDays(24), Location = "Online", Capacity = 15 }
    };
    public List<Registration> Registrations { get; } = new();
    public EventInfo? Find(int id) => Events.FirstOrDefault(e => e.Id == id);
    public int RegisteredCount(int eventId) => Registrations.Count(r => r.EventId == eventId);
    public bool Register(int eventId, Registration input, out string message)
    {
        var item = Find(eventId);
        if (item is null) { message = "Event not found."; return false; }
        if (item.Date.Date < DateTime.Today) { message = "Registration has closed."; return false; }
        if (RegisteredCount(eventId) >= item.Capacity) { message = "This event is full."; return false; }
        if (Registrations.Any(r => r.EventId == eventId && string.Equals(r.Email, input.Email.Trim(), StringComparison.OrdinalIgnoreCase)))
        { message = "This email is already registered for the event."; return false; }
        Registrations.Add(new Registration { EventId = eventId, Name = input.Name.Trim(), Email = input.Email.Trim() });
        message = "Registration successful!"; return true;
    }
    public bool SetAttendance(Guid id, bool attended, string? sessionEmail)
    {
        var registration = Registrations.FirstOrDefault(r => r.Id == id);
        if (registration is null || !string.Equals(registration.Email, sessionEmail, StringComparison.OrdinalIgnoreCase)) return false;
        registration.Attended = attended;
        return true;
    }
}
