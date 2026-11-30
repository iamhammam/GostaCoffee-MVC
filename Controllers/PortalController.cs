using GostaCoffee.Web.Data;
using GostaCoffee.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GostaCoffee.Web.Controllers;

public class PortalController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public PortalController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var user = await _db.StaffUsers
            .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == password);

        if (user == null)
        {
            ViewBag.Error = "بيانات الدخول غير صحيحة";
            return View();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role),
            new("PermOrders", user.CanManageOrders.ToString()),
            new("PermPublish", user.CanPublishPosts.ToString()),
            new("PermPrice", user.CanEditPrices.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction(nameof(Dashboard));
    }

    [Authorize]
    public async Task<IActionResult> Dashboard(string tab = "orders")
    {
        ViewBag.ActiveTab = tab;
        ViewBag.Orders = await _db.Orders.Include(o => o.Items).OrderBy(o => o.CreatedAt).ToListAsync();
        ViewBag.Menu = await _db.MenuItems.ToListAsync();
        ViewBag.Posts = await _db.Posts.OrderByDescending(p => p.CreatedAt).ToListAsync();
        ViewBag.Coupons = await _db.Coupons.ToListAsync();
        ViewBag.Staff = await _db.StaffUsers.Where(s => s.Role != "Admin").ToListAsync();
        return View();
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> AdvanceOrder(int id)
    {
        if (User.FindFirst("PermOrders")?.Value != "True") return Forbid();

        var order = await _db.Orders.FindAsync(id);
        if (order != null && order.StageIndex < 3)
        {
            order.StageIndex++;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard), new { tab = "orders" });
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> UpdatePrice(string id, decimal price)
    {
        if (User.FindFirst("PermPrice")?.Value != "True") return Forbid();

        var item = await _db.MenuItems.FindAsync(id);
        if (item != null && price >= 0)
        {
            item.Price = price;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard), new { tab = "prices" });
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> AddPost(string? text, IFormFile? mediaFile, string? videoUrl)
    {
        if (User.FindFirst("PermPublish")?.Value != "True") return Forbid();

        string mediaType = "none";
        string? savedUrl = null;

        if (mediaFile != null && mediaFile.Length > 0)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDir);
            var ext = Path.GetExtension(mediaFile.FileName);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await mediaFile.CopyToAsync(stream);

            mediaType = mediaFile.ContentType.StartsWith("video/") ? "video" : "image";
            savedUrl = $"/uploads/{fileName}";
        }
        else if (!string.IsNullOrWhiteSpace(videoUrl) && videoUrl.StartsWith("https://"))
        {
            mediaType = "video";
            savedUrl = videoUrl.Trim();
        }

        if (!string.IsNullOrWhiteSpace(text) || savedUrl != null)
        {
            _db.Posts.Add(new Post
            {
                Text = text?.Trim(),
                MediaType = mediaType,
                MediaUrl = savedUrl,
                CreatedBy = User.Identity?.Name ?? "موظف"
            });
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Dashboard), new { tab = "posts" });
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> DeletePost(int id)
    {
        if (User.FindFirst("PermPublish")?.Value != "True") return Forbid();
        var post = await _db.Posts.FindAsync(id);
        if (post != null)
        {
            _db.Posts.Remove(post);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard), new { tab = "posts" });
    }

    [Authorize(Roles = "Admin"), HttpPost]
    public async Task<IActionResult> AddStaff(string fullName, string username, string password, bool canOrders, bool canPublish, bool canPrice)
    {
        if (!string.IsNullOrWhiteSpace(fullName) && !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
        {
            if (!await _db.StaffUsers.AnyAsync(s => s.Username == username.Trim()))
            {
                _db.StaffUsers.Add(new StaffUser
                {
                    FullName = fullName.Trim(),
                    Username = username.Trim(),
                    PasswordHash = password,
                    Role = "Staff",
                    CanManageOrders = canOrders,
                    CanPublishPosts = canPublish,
                    CanEditPrices = canPrice
                });
                await _db.SaveChangesAsync();
            }
        }
        return RedirectToAction(nameof(Dashboard), new { tab = "staff" });
    }

    [Authorize(Roles = "Admin"), HttpPost]
    public async Task<IActionResult> DeleteStaff(int id)
    {
        var staff = await _db.StaffUsers.FindAsync(id);
        if (staff != null && staff.Role != "Admin")
        {
            _db.StaffUsers.Remove(staff);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard), new { tab = "staff" });
    }

    [Authorize(Roles = "Admin"), HttpPost]
    public async Task<IActionResult> CreateCoupon(string code, decimal percent, string scope, string[]? selectedIds)
    {
        if (!string.IsNullOrWhiteSpace(code) && percent > 0 && percent <= 100)
        {
            var cleanCode = code.Trim().ToUpper();
            var existing = await _db.Coupons.FirstOrDefaultAsync(c => c.Code == cleanCode);
            if (existing != null) _db.Coupons.Remove(existing);

            _db.Coupons.Add(new Coupon
            {
                Code = cleanCode,
                DiscountPercent = percent,
                ApplicableMenuItemIds = scope == "all" ? "all" : string.Join(",", selectedIds ?? Array.Empty<string>()),
                IsActive = true
            });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard), new { tab = "coupons" });
    }

    [Authorize(Roles = "Admin"), HttpPost]
    public async Task<IActionResult> ToggleCoupon(int id)
    {
        var coupon = await _db.Coupons.FindAsync(id);
        if (coupon != null)
        {
            coupon.IsActive = !coupon.IsActive;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard), new { tab = "coupons" });
    }

    [Authorize(Roles = "Admin"), HttpPost]
    public async Task<IActionResult> DeleteCoupon(int id)
    {
        var coupon = await _db.Coupons.FindAsync(id);
        if (coupon != null)
        {
            _db.Coupons.Remove(coupon);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Dashboard), new { tab = "coupons" });
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}
