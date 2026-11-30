using System.ComponentModel.DataAnnotations;

namespace GostaCoffee.Web.Models;

public class Post
{
    public int Id { get; set; }

    [MaxLength(1000)]
    public string? Text { get; set; }

    [MaxLength(20)]
    public string MediaType { get; set; } = "none";

    [MaxLength(500)]
    public string? MediaUrl { get; set; }

    [MaxLength(100)]
    public string CreatedBy { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
