using ProductCartMvc.Extensions;
using ProductCartMvc.Models;

namespace ProductCartMvc.Services;

public class CartService : ICartService
{
    private const string CartKey = "CART_SESSION";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ISession Session => _httpContextAccessor.HttpContext!.Session;

    public List<CartItem> GetCart()
        => Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

    public int GetCartCount()
        => GetCart().Sum(x => x.Quantity);

    public void AddToCart(Product product, int quantity = 1)
    {
        var cart = GetCart();
        var existing = cart.FirstOrDefault(x => x.ProductId == product.Id);
        if (existing is null)
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = quantity,
                ImageUrl = product.ImageUrl
            });
        }
        else
        {
            existing.Quantity += quantity;
        }
        Session.SetObject(CartKey, cart);
    }

    public void Increase(int productId)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            item.Quantity++;
            Session.SetObject(CartKey, cart);
        }
    }

    public void Decrease(int productId)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            item.Quantity--;
            if (item.Quantity <= 0)
                cart.Remove(item);
            Session.SetObject(CartKey, cart);
        }
    }

    public void Remove(int productId)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.ProductId == productId);
        if (item != null)
        {
            cart.Remove(item);
            Session.SetObject(CartKey, cart);
        }
    }

    public void Clear() => Session.Remove(CartKey);
}
