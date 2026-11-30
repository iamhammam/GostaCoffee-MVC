namespace GostaCoffee.Web.ViewModels;

public class CreateOrderDto
{
    public string Mode { get; set; } = "pickup";
    public string Branch { get; set; } = default!;
    public string? Note { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? CouponCode { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
}

public class CartItemDto
{
    public string MenuItemId { get; set; } = default!;
    public int Quantity { get; set; }
}
