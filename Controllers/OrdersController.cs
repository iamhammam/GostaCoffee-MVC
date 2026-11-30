using GostaCoffee.Web.Data;
using GostaCoffee.Web.Models;
using GostaCoffee.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GostaCoffee.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public OrdersController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("validate-coupon")]
    public async Task<IActionResult> ValidateCoupon([FromQuery] string code)
    {
        if (string.IsNullOrWhiteSpace(code)) return BadRequest();

        var coupon = await _db.Coupons
            .FirstOrDefaultAsync(c => c.IsActive && c.Code == code.Trim().ToUpper());

        if (coupon == null)
            return NotFound(new { message = "كود الخصم غير صحيح أو غير فعال" });

        return Ok(new
        {
            code = coupon.Code,
            percent = coupon.DiscountPercent,
            items = coupon.ApplicableMenuItemIds == "all"
                ? (object)"all"
                : coupon.ApplicableMenuItemIds.Split(',')
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        if (dto.Items == null || !dto.Items.Any())
            return BadRequest(new { message = "السلة فارغة" });

        var menuIds = dto.Items.Select(i => i.MenuItemId).ToList();
        var dbItems = await _db.MenuItems.Where(m => menuIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id);

        decimal subtotal = 0;
        var orderItems = new List<OrderItem>();

        foreach (var reqItem in dto.Items)
        {
            if (!dbItems.TryGetValue(reqItem.MenuItemId, out var menu)) continue;
            subtotal += menu.Price * reqItem.Quantity;
            orderItems.Add(new OrderItem
            {
                MenuItemName = menu.Name,
                Quantity = reqItem.Quantity,
                UnitPrice = menu.Price
            });
        }

        decimal discount = 0;
        if (!string.IsNullOrWhiteSpace(dto.CouponCode))
        {
            var coupon = await _db.Coupons
                .FirstOrDefaultAsync(c => c.IsActive && c.Code == dto.CouponCode.Trim().ToUpper());

            if (coupon != null)
            {
                var allowedIds = coupon.ApplicableMenuItemIds == "all"
                    ? null
                    : coupon.ApplicableMenuItemIds.Split(',').ToHashSet();

                decimal eligibleSum = dto.Items
                    .Where(i => dbItems.ContainsKey(i.MenuItemId) && (allowedIds == null || allowedIds.Contains(i.MenuItemId)))
                    .Sum(i => dbItems[i.MenuItemId].Price * i.Quantity);

                discount = Math.Round(eligibleSum * (coupon.DiscountPercent / 100m), 2);
            }
        }

        decimal deliveryFee = dto.Mode == "delivery" ? 1.00m : 0m;
        decimal total = Math.Max(0, subtotal - discount + deliveryFee);

        var order = new Order
        {
            OrderNumber = $"#GST-{Random.Shared.Next(1000, 9999)}",
            Mode = dto.Mode,
            BranchName = dto.Branch,
            CustomerNote = dto.Note,
            DeliveryAddress = dto.Address,
            CustomerPhone = dto.Phone,
            PickupCode = $"G-{Random.Shared.Next(10, 99)}",
            CourierName = dto.Mode == "delivery" ? "كابتن همام الملاعبة" : null,
            CourierPhone = dto.Mode == "delivery" ? "079-0000009" : null,
            Subtotal = subtotal,
            DiscountAmount = discount,
            DeliveryFee = deliveryFee,
            Total = total,
            CouponCode = dto.CouponCode,
            StageIndex = 0,
            Items = orderItems
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            id = order.OrderNumber,
            dbId = order.Id,
            mode = order.Mode,
            branch = order.BranchName,
            note = order.CustomerNote,
            address = order.DeliveryAddress,
            phone = order.CustomerPhone,
            pickupCode = order.PickupCode,
            courierName = order.CourierName,
            courierPhone = order.CourierPhone,
            total = order.Total,
            stageIndex = order.StageIndex,
            remainingSeconds = order.Mode == "pickup" ? 480 : 1500,
            items = order.Items.Select(i => new { name = i.MenuItemName, qty = i.Quantity, price = i.UnitPrice })
        });
    }

    [HttpGet("{orderNumber}")]
    public async Task<IActionResult> TrackOrder(string orderNumber)
    {
        var cleanNumber = Uri.UnescapeDataString(orderNumber);
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderNumber == cleanNumber);

        if (order == null) return NotFound();

        return Ok(new
        {
            id = order.OrderNumber,
            mode = order.Mode,
            branch = order.BranchName,
            note = order.CustomerNote,
            address = order.DeliveryAddress,
            pickupCode = order.PickupCode,
            courierName = order.CourierName,
            courierPhone = order.CourierPhone,
            total = order.Total,
            stageIndex = order.StageIndex,
            items = order.Items.Select(i => new { name = i.MenuItemName, qty = i.Quantity, price = i.UnitPrice })
        });
    }
}
