using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GostaCoffee.Web.Models;

public class Order
{
    public int Id { get; set; }

    [Required, MaxLength(25)]
    public string OrderNumber { get; set; } = default!;

    [Required, MaxLength(20)]
    public string Mode { get; set; } = "pickup";

    [Required, MaxLength(100)]
    public string BranchName { get; set; } = default!;

    [MaxLength(200)]
    public string? CustomerNote { get; set; }

    [MaxLength(250)]
    public string? DeliveryAddress { get; set; }

    [MaxLength(30)]
    public string? CustomerPhone { get; set; }

    [MaxLength(20)]
    public string PickupCode { get; set; } = default!;

    [MaxLength(100)]
    public string? CourierName { get; set; }

    [MaxLength(30)]
    public string? CourierPhone { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal DiscountAmount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal DeliveryFee { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [MaxLength(30)]
    public string? CouponCode { get; set; }

    public int StageIndex { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = default!;

    [Required, MaxLength(120)]
    public string MenuItemName { get; set; } = default!;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }
}
