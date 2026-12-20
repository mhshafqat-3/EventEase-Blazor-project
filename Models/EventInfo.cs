using System.ComponentModel.DataAnnotations;
namespace EventEase.Models;
public sealed class EventInfo
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Title { get; set; } = "";
    [Required, StringLength(1000)] public string Description { get; set; } = "";
    public DateTime Date { get; set; }
    [Required] public string Location { get; set; } = "";
    [Range(1,1000)] public int Capacity { get; set; } = 20;
}
