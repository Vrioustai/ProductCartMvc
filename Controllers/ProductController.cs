using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductCartMvc.Data;
using ProductCartMvc.Models.ViewModels;

namespace ProductCartMvc.Controllers;

public class ProductController : Controller
{
    private readonly AppDbContext _context;

    public ProductController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? keyword, int? categoryId)
    {
        var query = _context.Products
            .Include(x => x.Category)
            .Where(x => x.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(x => x.Name.Contains(keyword));

        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        ViewBag.Filter = new ProductFilterViewModel
        {
            Keyword = keyword,
            CategoryId = categoryId,
            Categories = await _context.Categories
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name })
                .ToListAsync()
        };

        var products = await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        return View(products);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

        if (product is null) return NotFound();
        return View(product);
    }
}
