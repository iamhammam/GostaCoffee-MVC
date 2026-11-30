using GostaCoffee.Web.Models;

namespace GostaCoffee.Web.ViewModels;

public class HomeViewModel
{
    public List<MenuItem> MenuItems { get; set; } = new();
    public List<Branch> Branches { get; set; } = new();
    public List<Post> Posts { get; set; } = new();
}
