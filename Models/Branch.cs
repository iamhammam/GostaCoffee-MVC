using System.ComponentModel.DataAnnotations;

namespace GostaCoffee.Web.Models;

public class Branch
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = default!;

    [MaxLength(100)]
    public string Subtitle { get; set; } = default!;

    [MaxLength(300)]
    public string Address { get; set; } = default!;

    [MaxLength(150)]
    public string WorkingHours { get; set; } = default!;

    [MaxLength(300)]
    public string MapUrl { get; set; } = default!;
}
