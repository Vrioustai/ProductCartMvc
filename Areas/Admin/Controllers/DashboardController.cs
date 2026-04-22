using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCartMvc.Data;

namespace ProductCartMvc.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalProducts = await _context.Products.CountAsync();
        ViewBag.TotalCategories = await _context.Categories.CountAsync();
        ViewBag.FeaturedProducts = await _context.Products.CountAsync(x => x.IsFeatured);
        ViewBag.LatestProducts = await _context.Products
            .Include(x => x.Category)
            .OrderByDescending(x => x.CreatedAt)
            .Take(5)
            .ToListAsync();
        return View();
    }
}
