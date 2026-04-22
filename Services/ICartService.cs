using ProductCartMvc.Models;

namespace ProductCartMvc.Services;

public interface ICartService
{
    List<CartItem> GetCart();
    int GetCartCount();
    void AddToCart(Product product, int quantity = 1);
    void Increase(int productId);
    void Decrease(int productId);
    void Remove(int productId);
    void Clear();
}
