using System.ComponentModel.DataAnnotations;

namespace GostaCoffee.Web.Models;

public class StaffUser
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = default!;

    [Required, MaxLength(50)]
    public string Username { get; set; } = default!;

    [Required]
    public string PasswordHash { get; set; } = default!;

    [Required, MaxLength(20)]
    public string Role { get; set; } = "Staff";

    public bool CanManageOrders { get; set; } = true;
    public bool CanPublishPosts { get; set; } = false;
    public bool CanEditPrices { get; set; } = false;
}
