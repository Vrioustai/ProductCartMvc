using Microsoft.AspNetCore.Mvc.Rendering;
using ProductCartMvc.Models;

namespace ProductCartMvc.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<Product> Products { get; set; } = new();
        public string? Keyword { get; set; }
        public int? CategoryId { get; set; }
        public List<SelectListItem> Categories { get; set; } = new();
    }
}