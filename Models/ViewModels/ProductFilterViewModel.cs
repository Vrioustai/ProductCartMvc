using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProductCartMvc.Models.ViewModels;

public class ProductFilterViewModel
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
}
