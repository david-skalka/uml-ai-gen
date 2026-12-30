using System.ComponentModel.DataAnnotations;

namespace UmlAiGenApi.Models;

public class Alarm
{
    public int Id { get; init; }

    [Required] [MaxLength(255)] public string Title { get; set; } = string.Empty;

    public DateTime Time { get; set; } = DateTime.UtcNow;
}