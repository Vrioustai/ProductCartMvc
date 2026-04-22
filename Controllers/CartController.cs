using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCartMvc.Data;
using ProductCartMvc.Services;

namespace ProductCartMvc.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly AppDbContext _context;
    private readonly ICartService _cartService;

    public CartController(AppDbContext context, ICartService cartService)
    {
        _context = context;
        _cartService = cartService;
    }

    public IActionResult Index()
    {
        var cart = _cartService.GetCart();
        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId)
    {
        var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == productId && x.IsActive);
        if (product is null)
            return Json(new { success = false, message = "Sản phẩm không tồn tại." });

        _cartService.AddToCart(product);
        return Json(new { success = true, message = "Đã thêm vào giỏ hàng.", count = _cartService.GetCartCount() });
    }

    public IActionResult Increase(int productId)
    {
        _cartService.Increase(productId);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Decrease(int productId)
    {
        _cartService.Decrease(productId);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Remove(int productId)
    {
        _cartService.Remove(productId);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Clear()
    {
        _cartService.Clear();
        return RedirectToAction(nameof(Index));
    }
}
