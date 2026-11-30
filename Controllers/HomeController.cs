using GostaCoffee.Web.Data;
using GostaCoffee.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GostaCoffee.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            MenuItems = await _db.MenuItems.Where(m => m.IsAvailable).ToListAsync(),
            Branches = await _db.Branches.ToListAsync(),
            Posts = await _db.Posts.OrderByDescending(p => p.CreatedAt).Take(12).ToListAsync()
        };
        return View(vm);
    }
}
