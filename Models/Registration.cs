using System.ComponentModel.DataAnnotations;
namespace EventEase.Models;
public sealed class Registration
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int EventId { get; set; }
    [Required, StringLength(80, MinimumLength = 2)] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public bool Attended { get; set; }
}
