using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GostaCoffee.Web.Models;

public class MenuItem
{
    [Key]
    [MaxLength(10)]
    public string Id { get; set; } = default!;

    [Required, MaxLength(50)]
    public string Category { get; set; } = default!;

    [Required, MaxLength(50)]
    public string CategoryLabel { get; set; } = default!;

    [Required, MaxLength(120)]
    public string Name { get; set; } = default!;

    [MaxLength(500)]
    public string Description { get; set; } = default!;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [MaxLength(40)]
    public string? Badge { get; set; }

    public bool IsAvailable { get; set; } = true;
}
