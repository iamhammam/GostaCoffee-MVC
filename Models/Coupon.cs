using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GostaCoffee.Web.Models;

public class Coupon
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string Code { get; set; } = default!;

    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercent { get; set; }

    [Required]
    public string ApplicableMenuItemIds { get; set; } = "all";

    public bool IsActive { get; set; } = true;
}
