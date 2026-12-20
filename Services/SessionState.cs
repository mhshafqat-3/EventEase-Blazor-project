namespace EventEase.Services;
// Scoped to the user's interactive circuit. This is a demo session, not authentication.
public sealed class SessionState
{
    public string DisplayName { get; set; } = "Guest";
    public string? Email { get; set; }
    public ICollection<Guid> MyRegistrations { get; } = new HashSet<Guid>();
}
